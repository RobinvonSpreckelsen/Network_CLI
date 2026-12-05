using ArpLookup;
using SharpPcap;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using PacketDotNet;
using System.Threading;
using System.Threading.Tasks;
class Programm
{
    static async Task Main()
    {
        bool correct = false;
        string JN;
        string targetip = "";

        while (correct == false) // Giving the user starting Information
        {
            Console.WriteLine("Type an the static IP Numbers of your Sub-Network");
            Console.WriteLine("|                                                 |");
            targetip = Console.ReadLine();
            Console.WriteLine("Your Scanning ----- " + targetip + ".xxx ...correct... J/N ");
            JN = Console.ReadLine();
            if (JN == "J")
            {
                correct = true;
            }
            if (JN == "j")
            {
                correct = true;
            }
            if (JN == "N")
            {
                Console.Clear();
            }
            if (JN == "n")
            {
                Console.Clear();
            }
        }
        Console.Clear();
        Console.WriteLine("Pinging for 180 IP-Adresses ...");
        Console.WriteLine("PING");

        for (int i = 0; i < 200; i++)
        {
            try
            {
                string name = "";
                string rtarget = targetip + "." + i;
                // Declaring Ping Class and Variable Name
                using Ping pingsend = new Ping();
                // Send the ping (target adress, max time before timeout)
                PingReply reply = await pingsend.SendPingAsync(rtarget, 400);

                if (reply.Status == IPStatus.Success)// Checking if Ping was succsessfull
                {
                    long responseTime = reply.RoundtripTime;// Time it took for the Pong to get Back
                    
                    //This Part gets the Hostname
                    try
                    {
                        IPHostEntry entry = Dns.GetHostEntry(rtarget);
                        if (entry != null)
                        {
                            name = entry.HostName;
                        }
                    }
                    catch (SocketException ex)
                    {
                        name = "N/A";
                    }
                    
                    //This Part gets the Mac Address
                    IPAddress parsedIP = IPAddress.Parse(rtarget);

                    PhysicalAddress macAddress = await Arp.LookupAsync(parsedIP);
                    string MacAdress;
                    if (macAddress != null)
                    {
                        MacAdress = macAddress.ToString();
                    }

                    else
                    {
                        MacAdress = "No Mac-Adress found";
                    }

                    // Write all the Information in the Console
                    Console.WriteLine("PONG " + i + ". Successfull, " + rtarget + " ---- " + responseTime + " ms "+ " -- " + name + " -- " +" Mac Address : " + MacAdress );

                }
            }

            //Catches if ping Request Chrashes or is invalid
            catch (PingException ex)
            {
                
            }
            catch (ArgumentNullException)
            {
                Console.WriteLine("Error: IP Address cannot be blank.");
            }
        }
    }
}






