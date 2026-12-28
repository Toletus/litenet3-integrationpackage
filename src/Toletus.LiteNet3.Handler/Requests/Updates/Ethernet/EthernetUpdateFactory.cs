using System.Globalization;

namespace Toletus.LiteNet3.Handler.Requests.Updates.Ethernet;

public class EthernetUpdateFactory
{
    public static EthernetUpdate CreateWithIpConfiguration(string ip, string mask, string gateway)
        => new()
        {
            Update = "ethernet",
            Data = new { ip = PadShortIp(ip), mask = PadShortIp(mask), gateway = PadShortIp(gateway) }
        };

    // The firmware rejects addresses shorter than 9 characters (e.g. "10.0.0.1") and reads each octet
    // as decimal, so leading zeros do not change the value.
    private static string PadShortIp(string address)
    {
        if (address is null || address.Length >= 9) return address!;

        var octets = address.Split('.');
        if (octets.Length != 4 || !octets.All(x => byte.TryParse(x, NumberStyles.None, CultureInfo.InvariantCulture, out _)))
            return address;

        return string.Join('.', octets.Select(x => x.PadLeft(3, '0')));
    }

    public static EthernetUpdate CreateWithStaticIp(bool staticIp)
        => new() { Update = "ethernet", Data = new { staticIp } };

    public static EthernetUpdate CreateWithMacAddress(string macAddress)
    {
        var mac = macAddress.Split(":");
        var macArray = mac.Select(x => Convert.ToInt32(x, 16)).ToArray();
        return new() { Update = "ethernet", Data = new { mac = macArray } };
    }
}