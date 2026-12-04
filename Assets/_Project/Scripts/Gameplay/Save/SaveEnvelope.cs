using System;
using UnityEngine;

namespace ChaosTower.Gameplay.Save
{
    // What a storage holds: {formatVersion, checksum, payload}, payload = GameProgress JSON, checksum = CRC-32 of
    // the payload. A mismatch means a damaged (truncated) record.
    [Serializable]
    public sealed class SaveEnvelope
    {
        public const int CurrentFormat = 1;

        public int formatVersion;
        public long checksum;
        public string payload;

        public static string Wrap(string payload) => JsonUtility.ToJson(new SaveEnvelope
        {
            formatVersion = CurrentFormat,
            checksum = Crc32.Compute(payload),
            payload = payload,
        });

        // False for anything unreadable: empty, not JSON, unknown format, wrong checksum.
        public static bool TryUnwrap(string raw, out string payload)
        {
            payload = null;
            if (string.IsNullOrEmpty(raw))
                return false;
            SaveEnvelope envelope;
            try
            {
                envelope = JsonUtility.FromJson<SaveEnvelope>(raw);
            }
            catch (Exception)
            {
                return false;
            }
            if (envelope == null || envelope.payload == null || envelope.formatVersion < 1
                || envelope.formatVersion > CurrentFormat || Crc32.Compute(envelope.payload) != envelope.checksum)
                return false;
            payload = envelope.payload;
            return true;
        }
    }
}
