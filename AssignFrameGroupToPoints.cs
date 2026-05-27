using SAP2000v1; 

namespace AssignFrameGroupToPoints { 
    public class cPlugin { 
        public int Main(ref cSapModel SapModel, ref cPluginCallback ISapPlugin) { 
            try { 
                SapModel.SelectObj.All(); 
                AssignPointsToFrameGroups(SapModel); 
                ISapPlugin.Finish(0); 
                return 0; 
            } catch { 
                ISapPlugin.Finish(1); 
                return 1; 
            } 
        } 
        public static void AssignPointsToFrameGroups(cSapModel SapModel) { //SetGroupAssign //GetGroupAssign //GetPoints 
            
            SapModel.SelectObj.All(); 
            
            int NumberItems = 0; 
            string[] ObjectName = new string[] { }; 
            int[] ObjType = new int[] { }; 
            
            SapModel.SelectObj.GetSelected(ref NumberItems, ref ObjType, ref ObjectName); 
            
            for (int i = 0; i < NumberItems; i++) { 
                if (ObjType[i] == 2) { 
                    string Point1 = null; 
                    string Point2 = null; 
                    
                    SapModel.FrameObj.GetPoints(ObjectName[i], ref Point1, ref Point2); 
                    
                    int NumberGroups = 0; 
                    string[] Groups = new string[] { }; 
                    
                    SapModel.FrameObj.GetGroupAssign(ObjectName[i], ref NumberGroups, ref Groups); 
                    
                    foreach (string Group in Groups) { 
                        SapModel.PointObj.SetGroupAssign(Point1, Group); 
                        SapModel.PointObj.SetGroupAssign(Point2, Group); 
                    } 
                } 
            } 
            
            SapModel.SelectObj.ClearSelection(); 
        } 
    } 
}