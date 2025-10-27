#region Using directives
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.UI;
using FTOptix.HMIProject;
using FTOptix.NativeUI;
using FTOptix.WebUI;
using FTOptix.Retentivity;
using FTOptix.CoreBase;
using FTOptix.Core;
using FTOptix.NetLogic;
using FTOptix.S7TiaProfinet;
using FTOptix.CommunicationDriver;
using FTOptix.Alarm;
using FTOptix.CODESYS;
#endregion

public class DesignTimeNetLogic1 : BaseNetLogic
{
    [ExportMethod]
    public void WriteLogs()
    {
        // Insert code to be executed by the method
        Log.Info("This is an info message");
    }

    [ExportMethod]
    public void GeneratesAlarms()
    {
        // Insert code to be executed by the method
        for (int i = 0; i < 20; i++)
        {
            var myAlarm = InformationModel.Make<DigitalAlarm>("MyAlarm_" +  i);
            myAlarm.Message = "Test alarm " + i;
            Project.Current.Get("Alarms").Add(myAlarm);
        }
    }
}
