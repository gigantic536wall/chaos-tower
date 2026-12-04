// Static server for local WebGL builds (PC browser and phones in the same Wi-Fi network).
// Usage: node Tools/serve-webgl.mjs [buildDir=Builds/WebGL_Dev] [port=8000]
// Builds use Decompression Fallback (*.unityweb), so no Content-Encoding headers are needed.
// Phones have no visible console, so index.html gets a small script that forwards the page's console
// and errors to POST /__log; they are printed here together with every request.
import http from 'node:http';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';

const root = path.resolve(process.argv[2] ?? 'Builds/WebGL_Dev');
const port = Number(process.argv[3] ?? 8000);

const contentTypes = {
  '.html': 'text/html; charset=utf-8',
  '.js': 'application/javascript',
  '.css': 'text/css',
  '.json': 'application/json',
  '.wasm': 'application/wasm',
  '.png': 'image/png',
  '.jpg': 'image/jpeg',
  '.ico': 'image/x-icon',
  '.svg': 'image/svg+xml',
};

// Injected into index.html only by this server, never into the build itself.
const logForwarder = `<script>(function () {
  var queue = [], timer = null;
  function send() {
    timer = null;
    if (!queue.length) return;
    var body = queue.join('\\n'); queue = [];
    try { navigator.sendBeacon ? navigator.sendBeacon('/__log', body) : fetch('/__log', { method: 'POST', body: body }); } catch (e) {}
  }
  function push(level, args) {
    var parts = [];
    for (var i = 0; i < args.length; i++) {
      var a = args[i];
      parts.push(a instanceof Error ? (a.stack || a.message) : typeof a === 'object' ? (function () { try { return JSON.stringify(a); } catch (e) { return String(a); } })() : String(a));
    }
    queue.push(level + ' ' + parts.join(' '));
    if (!timer) timer = setTimeout(send, 300);
  }
  ['log', 'info', 'warn', 'error'].forEach(function (level) {
    var original = console[level];
    console[level] = function () { push(level, arguments); return original.apply(console, arguments); };
  });
  window.addEventListener('error', function (e) { push('ERROR', [e.message + ' @ ' + e.filename + ':' + e.lineno]); });
  window.addEventListener('unhandledrejection', function (e) { push('REJECT', [e.reason]); });
  push('info', ['page ' + location.href + ' | ' + navigator.userAgent + ' | ' + innerWidth + 'x' + innerHeight + ' dpr ' + devicePixelRatio +
    ' | secure ' + window.isSecureContext + ' | caches ' + ('caches' in window) + ' | webgl2 ' + !!document.createElement('canvas').getContext('webgl2')]);
})();</script>`;

if (!fs.existsSync(path.join(root, 'index.html'))) {
  console.error(`index.html not found in ${root}. Build first: Tools → Build WebGL.`);
  process.exit(1);
}

function clientOf(req) {
  return (req.socket.remoteAddress ?? '?').replace('::ffff:', '');
}

function handleLog(req, res) {
  let body = '';
  req.setEncoding('utf8');
  req.on('data', (chunk) => { body += chunk; });
  req.on('end', () => {
    for (const line of body.split('\n')) console.log(`[${clientOf(req)}] ${line}`);
    res.writeHead(204).end();
  });
}

const server = http.createServer((req, res) => {
  if (req.method === 'POST' && req.url === '/__log') {
    handleLog(req, res);
    return;
  }

  const urlPath = decodeURIComponent(new URL(req.url, 'http://localhost').pathname);
  let filePath = path.normalize(path.join(root, urlPath));
  if (filePath !== root && !filePath.startsWith(root + path.sep)) {
    res.writeHead(403).end();
    return;
  }
  if (fs.existsSync(filePath) && fs.statSync(filePath).isDirectory()) {
    filePath = path.join(filePath, 'index.html');
  }
  fs.stat(filePath, (err, stat) => {
    if (err || !stat.isFile()) {
      console.log(`[${clientOf(req)}] 404 ${urlPath}`);
      res.writeHead(404).end('Not found');
      return;
    }
    console.log(`[${clientOf(req)}] 200 ${urlPath} (${stat.size} B)`);
    const headers = {
      'Content-Type': contentTypes[path.extname(filePath).toLowerCase()] ?? 'application/octet-stream',
      'Last-Modified': stat.mtime.toUTCString(),
      'Cache-Control': 'no-cache',
    };
    if (path.basename(filePath) === 'index.html') {
      const html = Buffer.from(fs.readFileSync(filePath, 'utf8').replace('<head>', '<head>' + logForwarder), 'utf8');
      res.writeHead(200, { ...headers, 'Content-Length': html.length }).end(html);
      return;
    }
    res.writeHead(200, { ...headers, 'Content-Length': stat.size });
    fs.createReadStream(filePath).pipe(res);
  });
});

server.listen(port, '0.0.0.0', () => {
  console.log(`Serving ${root}`);
  console.log(`  PC:    http://localhost:${port}/`);
  for (const [name, addresses] of Object.entries(os.networkInterfaces())) {
    for (const a of addresses ?? []) {
      if (a.family === 'IPv4' && !a.internal) console.log(`  Phone: http://${a.address}:${port}/  (${name})`);
    }
  }
});
