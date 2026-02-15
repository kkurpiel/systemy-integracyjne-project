using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Utils
{
    public static class AppParams
    {
        /// <summary>
        /// Host RabbitMq
        /// </summary>
        public static string RabbitMqHost { get; set; } = null!;

        /// <summary>
        /// Użytkownik RabbitMq
        /// </summary>
        public static string RabbitMqUser { get; set; } = null!;

        /// <summary>
        /// Hasło użytkownika RabbitMq
        /// </summary>
        public static string RabbitMqPassword { get; set; } = null!;

        /// <summary>
        /// Ścieżka importu plików
        /// </summary>
        public static string ImportDirectory { get; set; } = null!;
    }
}
