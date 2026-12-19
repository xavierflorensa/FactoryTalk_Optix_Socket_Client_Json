#region Using directives
using System;
using System.Globalization;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.HMIProject;
using FTOptix.UI;
using FTOptix.NativeUI;
using FTOptix.Core;
using FTOptix.CoreBase;
using FTOptix.NetLogic;
using System.Net.Sockets;
using System.Threading;
using System.IO.Pipes;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Diagnostics;
#endregion
public class RuntimeNetLogic1 : FTOptix.NetLogic.BaseNetLogic
{ 
    
    TcpClient client = new TcpClient("127.0.0.1", 2000);
    
    [ExportMethod]
    
    public void Message_send(
        NodeId textboxNodeId,
        NodeId textboxNodeId2, 
        NodeId textboxNodeId4,
        NodeId textboxNodeId5,
        NodeId textboxNodeId6,
        NodeId textboxNodeId7,
        NodeId textboxNodeId8,
        NodeId textboxNodeId9,
        NodeId textboxNodeId28
        )
    {
        var textbox = InformationModel.Get<TextBox>(textboxNodeId);
        var textbox2 = InformationModel.Get<TextBox>(textboxNodeId2);
        var textbox4 = InformationModel.Get<TextBox>(textboxNodeId4);
        var textbox5 = InformationModel.Get<TextBox>(textboxNodeId5);
        var textbox6 = InformationModel.Get<TextBox>(textboxNodeId6);
        var textbox7 = InformationModel.Get<TextBox>(textboxNodeId7);
        var textbox8 = InformationModel.Get<TextBox>(textboxNodeId8);
        var textbox9 = InformationModel.Get<TextBox>(textboxNodeId9);
        var textbox28 = InformationModel.Get<TextBox>(textboxNodeId28);


        textbox.Text = $"{{PLCWriteVariable1:{textbox28.Text}}}";
        Log.Info("A button has been pressed");
        //textbox.FontSize = 40;
        var missatge = textbox.Text;
        string messageToSend = missatge;
        int byteCount = Encoding.ASCII.GetByteCount(messageToSend + 1);
        byte[] sendData = Encoding.ASCII.GetBytes(messageToSend);
        NetworkStream stream = client.GetStream();
        var localEndPoint = client.Client.LocalEndPoint;
        Log.Info($"Local client endpoint: {localEndPoint}");
        stream.Write(sendData, 0, sendData.Length);
        //Console.WriteLine("sending data to server...");
        Log.Info("sending data to server...");
        StreamReader sr = new StreamReader(stream);
        string response = sr.ReadLine();
        //Console.WriteLine(response);
        Log.Info(response);
        textbox2.Text = response;

        SetTextboxValue(response, "PLCvariable1", textbox4);
        SetTextboxValue(response, "PLCvariable2", textbox5);
        SetTextboxValue(response, "PLCvariable3", textbox6);
        SetTextboxValue(response, "PLCvariable1_1100", textbox7);
        SetTextboxValue(response, "PLCvariable2_1100", textbox8);
        SetTextboxValue(response, "PLCvariable3_1100", textbox9);
        
    }

    private void SetTextboxValue(string response, string variableName, TextBox textbox)
    {
        var pattern = $@"(?:^|[{{,]\s*)""?{Regex.Escape(variableName)}""?\s*:\s*(?<quote>"")?(?<value>-?[0-9]+(?:,[0-9]{{3}})*)(?(quote)"")(?=\s*(?:,|}}))";
        var match = Regex.Match(response ?? string.Empty, pattern);
        if (match.Success &&
            int.TryParse(match.Groups["value"].Value.Replace(",", string.Empty), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
        {
            textbox.Text = value.ToString(CultureInfo.InvariantCulture);
            return;
        }

        Log.Error($"Could not parse a 32-bit integer for {variableName} from response: {response}");
    }
 }
