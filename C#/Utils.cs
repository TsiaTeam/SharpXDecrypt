using System;
using System.Collections.Generic;
//using System.DirectoryServices;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;

namespace SharpXDecrypt
{
    class Utils
    {
        public struct UserSID
        {
            public string Name;
            public string SID;
        }
        public static UserSID GetUserSID()
        {
            UserSID userSID;
            Console.WriteLine("[*] Start GetUserSID....");
            //WindowsIdentity current = WindowsIdentity.GetCurrent();
            Console.WriteLine("[*] Plz input Username: ");
            userSID.Name = System.Console.ReadLine();
            Console.WriteLine("[*] Plz input Sid: ");
            userSID.SID = System.Console.ReadLine();
            Console.WriteLine("  Username: " + userSID.Name);
            Console.WriteLine("  userSID: " + userSID.SID);
            Console.WriteLine("[*] GetUserSID Success !");
            Console.WriteLine();
            return userSID;
        }
    }
}
