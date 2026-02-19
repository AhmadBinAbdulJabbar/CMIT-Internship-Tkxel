using System;
using System.Collections.Generic;
using System.Text;

namespace AdoDemo
{
    internal class Customer
    {
        private string _firstName;
        private string _lastName;

        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; }
        }

        public string LastName { get => _lastName; set => _lastName = value; }


        public string GetFullName()
        {
            return $"{FirstName}, {LastName}";
        }

    }
}
