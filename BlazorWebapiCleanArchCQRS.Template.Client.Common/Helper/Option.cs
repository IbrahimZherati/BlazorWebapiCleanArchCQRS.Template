using System.Collections.Generic;

public class Option
{
   #region DataGrid Options

   

   public static int pageSize = 10;
   public static int selectPageSize = 10;
   public static IEnumerable<int> pageSizeOptions = new int[] { 10, 20, 30 };
   public static string pagingSummaryFormat = "Displaying page {0} of {1} <b>(total {2} records)</b>";
   public static string ColSize { get; set; } = "200px";
   public static string CompanyName { get; set; } = "شركة الاهلية";
   public static string DefMovementType { get; set; } = "نقل";

   public static string? defClientId { get; set; } = "def";

   #endregion
}