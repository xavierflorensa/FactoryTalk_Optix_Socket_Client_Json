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
        NodeId textboxNodeId10,
        NodeId textboxNodeId11,
        NodeId textboxNodeId12,
        NodeId textboxNodeId13,
        NodeId textboxNodeId14,
        NodeId textboxNodeId15,
        NodeId textboxNodeId16,
        NodeId textboxNodeId17,
        NodeId textboxNodeId18,
        NodeId textboxNodeId19,
        NodeId textboxNodeId20,
        NodeId textboxNodeId21,
        NodeId textboxNodeId22,
        NodeId textboxNodeId23,
        NodeId textboxNodeId24,
        NodeId textboxNodeId25,
        NodeId textboxNodeId26,
        NodeId textboxNodeId27,
        NodeId textboxNodeId28,
        NodeId textboxNodeId29,
        NodeId textboxNodeId30,
        NodeId textboxNodeId31,
        NodeId textboxNodeId32,
        NodeId textboxNodeId33,
        NodeId textboxNodeId34,
        NodeId textboxNodeId35,
        NodeId textboxNodeId36,
        NodeId textboxNodeId37,
        NodeId textboxNodeId38,
        NodeId textboxNodeId39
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
        var textbox10 = InformationModel.Get<TextBox>(textboxNodeId10);
        var textbox11 = InformationModel.Get<TextBox>(textboxNodeId11);
        var textbox12 = InformationModel.Get<TextBox>(textboxNodeId12);
        var textbox13 = InformationModel.Get<TextBox>(textboxNodeId13);
        var textbox14 = InformationModel.Get<TextBox>(textboxNodeId14);
        var textbox15 = InformationModel.Get<TextBox>(textboxNodeId15);
        var textbox16 = InformationModel.Get<TextBox>(textboxNodeId16);
        var textbox17 = InformationModel.Get<TextBox>(textboxNodeId17);
        var textbox18 = InformationModel.Get<TextBox>(textboxNodeId18);
        var textbox19 = InformationModel.Get<TextBox>(textboxNodeId19);
        var textbox20 = InformationModel.Get<TextBox>(textboxNodeId20);
        var textbox21 = InformationModel.Get<TextBox>(textboxNodeId21);
        var textbox22 = InformationModel.Get<TextBox>(textboxNodeId22);
        var textbox23 = InformationModel.Get<TextBox>(textboxNodeId23);
        var textbox24 = InformationModel.Get<TextBox>(textboxNodeId24);
        var textbox25 = InformationModel.Get<TextBox>(textboxNodeId25);
        var textbox26 = InformationModel.Get<TextBox>(textboxNodeId26);
        var textbox27 = InformationModel.Get<TextBox>(textboxNodeId27);
        var textbox28 = InformationModel.Get<TextBox>(textboxNodeId28);
        var textbox29 = InformationModel.Get<TextBox>(textboxNodeId29);
        var textbox30 = InformationModel.Get<TextBox>(textboxNodeId30);
        var textbox31 = InformationModel.Get<TextBox>(textboxNodeId31);
        var textbox32 = InformationModel.Get<TextBox>(textboxNodeId32);
        var textbox33 = InformationModel.Get<TextBox>(textboxNodeId33);
        var textbox34 = InformationModel.Get<TextBox>(textboxNodeId34);
        var textbox35 = InformationModel.Get<TextBox>(textboxNodeId35);
        var textbox36 = InformationModel.Get<TextBox>(textboxNodeId36);
        var textbox37 = InformationModel.Get<TextBox>(textboxNodeId37);
        var textbox38 = InformationModel.Get<TextBox>(textboxNodeId38);
        var textbox39 = InformationModel.Get<TextBox>(textboxNodeId39);

        //textbox.Text = $"{{PLCWriteVariable1:{textbox28.Text}}}";
        textbox.Text = $"{{PLCWriteVariable1:{textbox28.Text},PLCWriteVariable2:{textbox29.Text},PLCWriteVariable3:{textbox30.Text},PLCWriteVariable4:{textbox31.Text},PLCWriteVariable5:{textbox32.Text},PLCWriteVariable6:{textbox33.Text},PLCWriteVariable7:{textbox34.Text},PLCWriteVariable8:{textbox35.Text},PLCWriteVariable9:{textbox36.Text},PLCWriteVariable10:{textbox37.Text},PLCWriteVariable11:{textbox38.Text},PLCWriteVariable12:{textbox39.Text}}}";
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

        //fet per Xavier Florensa
        SetTextboxValue(response, "PLCvariable7", textbox10);
        SetTextboxValue(response, "PLCvariable8", textbox11);
        SetTextboxValue(response, "PLCvariable9", textbox12);
        SetTextboxValue(response, "PLCvariable10", textbox13);
        SetTextboxValue(response, "PLCvariable11", textbox14);
        SetTextboxValue(response, "PLCvariable12", textbox15);
        SetTextboxValue(response, "PLCvariable13", textbox16);
        SetTextboxValue(response, "PLCvariable14", textbox17);
        SetTextboxValue(response, "PLCvariable15", textbox18);
        SetTextboxValue(response, "PLCvariable16", textbox19);
        SetTextboxValue(response, "PLCvariable17", textbox20);
        SetTextboxValue(response, "PLCvariable18", textbox21);
        SetTextboxValue(response, "PLCvariable19", textbox22);
        SetTextboxValue(response, "PLCvariable20", textbox23);
        SetTextboxValue(response, "PLCvariable21", textbox24);
        SetTextboxValue(response, "PLCvariable22", textbox25);
        SetTextboxValue(response, "PLCvariable23", textbox26);
        SetTextboxValue(response, "PLCvariable24", textbox27);


        //fet per Xavier Florensa
        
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
