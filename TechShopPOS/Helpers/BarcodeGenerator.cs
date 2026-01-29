namespace TechShopPOS.Helpers
{
    public static class BarcodeGenerator
    {
        public static string Generate()
        {
            // Example: 12-digit POS barcode
            return DateTime.Now.Ticks.ToString().Substring(5, 12);
        }
    }
}

