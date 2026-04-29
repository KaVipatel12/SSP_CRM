using System;
using System.Linq;

namespace CRM_Api.Helpers
{
    public static class AustralianFinancialValidator
    {
        /// <summary>
        /// Validates an Australian Business Number (ABN).
        /// Algorithm: Weighted Modulo 89
        /// </summary>
        public static bool ValidateABN(string? abn)
        {
            if (string.IsNullOrWhiteSpace(abn)) return true; // Allow null/empty, use [Required] if needed

            // Remove spaces and non-digits
            abn = new string(abn.Where(char.IsDigit).ToArray());

            if (abn.Length != 11) return false;

            int[] weights = { 10, 1, 3, 5, 7, 9, 11, 13, 15, 17, 19 };
            int sum = 0;

            for (int i = 0; i < 11; i++)
            {
                int digit = int.Parse(abn[i].ToString());
                if (i == 0) digit -= 1; // Subtract 1 from the first digit
                sum += digit * weights[i];
            }

            return sum % 89 == 0;
        }

        /// <summary>
        /// Validates an Australian Tax File Number (TFN).
        /// Algorithm: Modulo 11
        /// </summary>
        public static bool ValidateTFN(string? tfn)
        {
            if (string.IsNullOrWhiteSpace(tfn)) return true;

            // Remove spaces and non-digits
            tfn = new string(tfn.Where(char.IsDigit).ToArray());

            if (tfn.Length == 8)
            {
                int[] weights = { 10, 7, 8, 4, 6, 3, 5, 1 };
                int sum = 0;
                for (int i = 0; i < 8; i++)
                {
                    sum += int.Parse(tfn[i].ToString()) * weights[i];
                }
                return sum % 11 == 0;
            }
            else if (tfn.Length == 9)
            {
                int[] weights = { 1, 4, 3, 7, 5, 8, 6, 9, 10 };
                int sum = 0;
                for (int i = 0; i < 9; i++)
                {
                    sum += int.Parse(tfn[i].ToString()) * weights[i];
                }
                return sum % 11 == 0;
            }

            return false;
        }

        /// <summary>
        /// Validates an Australian Company Number (ACN).
        /// Algorithm: Weighted Modulo 10
        /// </summary>
        public static bool ValidateACN(string? acn)
        {
            if (string.IsNullOrWhiteSpace(acn)) return true;

            // Remove spaces and non-digits
            acn = new string(acn.Where(char.IsDigit).ToArray());

            if (acn.Length != 9) return false;

            int[] weights = { 8, 7, 6, 5, 4, 3, 2, 1 };
            int sum = 0;

            for (int i = 0; i < 8; i++)
            {
                sum += int.Parse(acn[i].ToString()) * weights[i];
            }

            int remainder = sum % 10;
            int complement = (10 - remainder) % 10;
            int checkDigit = int.Parse(acn[8].ToString());

            return checkDigit == complement;
        }
    }
}
