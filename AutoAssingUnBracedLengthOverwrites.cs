using SAP2000v1; 
using System; 
using System.Collections.Generic; 

namespace AutoAssingUnBracedLengthOverwrites { 
    public class cPlugin { 
        public int Main(ref cSapModel SapModel, ref cPluginCallback ISapPlugin) { 
            
            try { 
                
                int NumberItems = 0; 
                string[] ObjectName = new string[] { }; 
                int[] ObjType = new int[] { }; 
                
                SapModel.SelectObj.GetSelected(ref NumberItems, ref ObjType, ref ObjectName); 
                
                double TotalLength = 0; 
                Dictionary<string,double> FramesLength = new Dictionary<string,double>(); 
                
                for (int i = 0; i < NumberItems; i++) { 
                    
                    if (ObjType[i] == 2) { 
                        
                        string Point1 = null; 
                        string Point2 = null; 
                        
                        SapModel.FrameObj.GetPoints(ObjectName[i], ref Point1, ref Point2); 
                        
                        double x1 = 0, y1 = 0, z1 = 0; 
                        double x2 = 0, y2 = 0, z2 = 0; 
                        
                        SapModel.PointObj.GetCoordCartesian(Point1, ref x1, ref y1, ref z1); 
                        SapModel.PointObj.GetCoordCartesian(Point2, ref x2, ref y2, ref z2); 
                        
                        double length = Math.Sqrt( Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2) + Math.Pow(z2 - z1, 2) ); 
                        
                        TotalLength += length; 
                        
                        FramesLength.Add(ObjectName[i] , length); 
                        
                    } 
                    
                } 
                
                for (int i = 0; i < NumberItems; i++) { 
                    
                    if (ObjType[i] == 2) { 
                        
                        double length = 0; 
                        
                        FramesLength.TryGetValue(ObjectName[i] , out length); 
                        
                        if(length != 0){ 
                            SapModel.DesignSteel.AISC360_16.SetOverwrite(ObjectName[i] , 18 , TotalLength / length); 
                            SapModel.DesignSteel.AISC360_16.SetOverwrite(ObjectName[i] , 19 , TotalLength / length); 
                            
                        } 
                        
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