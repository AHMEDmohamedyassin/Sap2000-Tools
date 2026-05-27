using SAP2000v1; 
using Microsoft.VisualBasic; 
using System.Windows.Forms; 

namespace UnBracedLengthOverwrites { 
    public class cPlugin { 
        public int Main(ref cSapModel SapModel, ref cPluginCallback ISapPlugin) { 
            
            try { 
                string major = Interaction.InputBox("Enter major ratio:", "SAP2000 Input"); 
                string minor = Interaction.InputBox("Enter minor ratio:", "SAP2000 Input"); 
                long majorLong = 0; 
                long minorLong = 0; 
                long.TryParse(major, out majorLong); 
                long.TryParse(minor, out minorLong); 
                int NumberItems = 0; 
                string[] ObjectName = new string[] { }; 
                int[] ObjType = new int[] { }; 
                
                SapModel.SelectObj.GetSelected(ref NumberItems, ref ObjType, ref ObjectName); 
                
                for (int i = 0; i < NumberItems; i++) { 
                    
                    if (ObjType[i] == 2) { 
                        
                        if(majorLong != 0 ) 
                            SapModel.DesignSteel.AISC360_16.SetOverwrite(ObjectName[i] , 18 , majorLong); 
                            
                        if(minorLong != 0) 
                            SapModel.DesignSteel.AISC360_16.SetOverwrite(ObjectName[i] , 19 , minorLong); 
                            
                    } 
                } 
                
                ISapPlugin.Finish(0); 
                return 0; 
            } catch { 
                ISapPlugin.Finish(1); 
                return 1; 
            } 
        } 
    } 
}