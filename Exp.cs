
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string destinationFolder = @"C:\SQLScripts\Output";

        string[] sourceFiles =
        {
            @"\\louappwts5001\duaslogs\CCMU\001\232\CCM87084_CFA_Dental_Data.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\219\AUDIT_HISTORY_INCREMENTAL_86432CCM_20261103_VXS.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\211\CCM64932_PrepaySavings_YOY.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\211\CCM64932_Prepay_Completed_Audits_MOM.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\196\CCM57058_Automation_vs_Manual_Audit.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\192\QD_46499_Postpay_Pareo_Claim_Receipt_Sum.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\191\QD_46486_Pareo_Postpay_Open_audit_inventory.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\181\CCM54866_PPI_FIN_OPS_POSTPAY_INVENTORY_PROGRESSION_SUM.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\178\CCM52161_Postpay_Controlled_Default.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\170\QD_48184_Postpay_Completed_Claims.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\169\QD_45520_PPI_Postpay_Cycle_Time.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\144\QD_35067_02_Prepay_Cancel.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\111\Monthly_1725_01.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\108\QD_22526_PPI_FIN_OPS_PREPAY_OPEN_INVENTORY_Pareo_ver.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\103\QD19065_FR_Metrics_01_Setups_W_State_Code.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\103\QD19065_FR_Metrics_02_Collect_W_State_Code.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\066\Pareo_Claim_Common_History_3.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\066\Req_1725_Daily.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\021\QD19738_01_PPI_FIN_OPS_POSTPAY_OPEN_AUDITS.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\016\QD19738_02_PPI_FIN_OPS_POSTPAY_INVENTORY_PROGRESSION_SUM.sql",
            @"\\louappwts5001\duaslogs\CCMU\001\012\FIN_SSIS_PACK_SQL_FLUS.sql"
        };

        Directory.CreateDirectory(destinationFolder);

        int success = 0;
        int failed = 0;

        foreach (string sourceFile in sourceFiles)
        {
            try
            {
                string fileName = Path.GetFileName(sourceFile);

                string destinationFile = Path.Combine(
                    destinationFolder, fileName);

                File.Copy(sourceFile, destinationFile, false);

                Console.WriteLine("Copied: " + fileName);

                success++;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed: " + sourceFile);
                Console.WriteLine(ex.Message);

                failed++;
            }
        }

        Console.WriteLine("--------------------------");
        Console.WriteLine("Total Files : " + sourceFiles.Length);
        Console.WriteLine("Copied      : " + success);
        Console.WriteLine("Failed      : " + failed);

        Console.ReadLine();
    }
}
