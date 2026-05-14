using System.Text;

namespace PhoneDataWinForms;

public sealed class PhoneDataLookup
{
    private const int HeaderLength = 8;
    private const int IndexRecordLength = 9;
    private readonly byte[] _content;
    private readonly int _firstOffset;

    private static readonly Dictionary<byte, string> CardTypeMap = new()
    {
        [0x01] = "中国移动",
        [0x02] = "中国联通",
        [0x03] = "中国电信",
        [0x04] = "中国电信虚拟运营商",
        [0x05] = "中国联通虚拟运营商",
        [0x06] = "中国移动虚拟运营商",
        [0x07] = "中国广电",
        [0x08] = "中国广电虚拟运营商",
    };

    public PhoneDataLookup(string datPath)
    {
        if (!File.Exists(datPath))
        {
            throw new FileNotFoundException("找不到 phone.dat", datPath);
        }

        _content = File.ReadAllBytes(datPath);
        if (_content.Length < HeaderLength)
        {
            throw new InvalidDataException("phone.dat 文件格式不正确。");
        }

        _firstOffset = ReadInt32LE(_content, 4);
    }

    public PhoneRecord Find(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber) || phoneNumber.Length is < 7 or > 11)
        {
            throw new ArgumentException("手机号长度必须在 7~11 位。", nameof(phoneNumber));
        }

        if (!uint.TryParse(phoneNumber[..7], out var firstSeven))
        {
            throw new ArgumentException("手机号格式不正确。", nameof(phoneNumber));
        }

        var left = 0;
        var right = (_content.Length - _firstOffset) / IndexRecordLength;

        while (left <= right)
        {
            var mid = (left + right) / 2;
            var offset = _firstOffset + mid * IndexRecordLength;
            if (offset >= _content.Length)
            {
                break;
            }

            var currentPhone = ReadInt32LE(_content, offset);
            var recordOffset = ReadInt32LE(_content, offset + 4);
            var cardType = _content[offset + 8];

            if (currentPhone > firstSeven)
            {
                right = mid - 1;
            }
            else if (currentPhone < firstSeven)
            {
                left = mid + 1;
            }
            else
            {
                var recordRaw = ReadNullTerminated(recordOffset);
                var parts = recordRaw.Split('|');
                if (parts.Length < 4)
                {
                    throw new InvalidDataException("记录区数据格式不正确。");
                }

                var cardTypeName = CardTypeMap.TryGetValue(cardType, out var mapped)
                    ? mapped
                    : "未知电信运营商";

                return new PhoneRecord
                {
                    PhoneNum = phoneNumber,
                    Province = parts[0],
                    City = parts[1],
                    ZipCode = parts[2],
                    AreaZone = parts[3],
                    CardType = cardTypeName,
                };
            }
        }

        throw new KeyNotFoundException("找不到该手机号段数据。");
    }

    private static int ReadInt32LE(byte[] buffer, int start)
    {
        return buffer[start]
               | (buffer[start + 1] << 8)
               | (buffer[start + 2] << 16)
               | (buffer[start + 3] << 24);
    }

    private string ReadNullTerminated(int recordOffset)
    {
        var end = recordOffset;
        while (end < _content.Length && _content[end] != 0)
        {
            end++;
        }

        return Encoding.UTF8.GetString(_content, recordOffset, end - recordOffset);
    }
}

public sealed class PhoneRecord
{
    public required string PhoneNum { get; init; }
    public required string Province { get; init; }
    public required string City { get; init; }
    public required string ZipCode { get; init; }
    public required string AreaZone { get; init; }
    public required string CardType { get; init; }
    public bool IsVirtualOperator => CardType.Contains("虚拟运营商", StringComparison.Ordinal);
}
