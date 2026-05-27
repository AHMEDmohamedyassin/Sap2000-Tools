using SAP2000v1; 
using System; 
using System.Collections.Generic; 
using Microsoft.VisualBasic; 
using System.Windows.Forms; 

namespace AnalysisDesignIterations { 
    public class cPlugin { 
        public int Main(ref cSapModel SapModel, ref cPluginCallback ISapPlugin) { 
            try { 
                string GroupName = "0 - Ananlysis Design Iteration Tool"; 
                int dummyc = 0; 
                bool dummy = false; 
                long GroupExists = SapModel.GroupDef.GetGroup( GroupName, 
                                                                ref dummyc, ref dummy , ref dummy , 
                                                                ref dummy , ref dummy, ref dummy , 
                                                                ref dummy , ref dummy , ref dummy, 
                                                                ref dummy , ref dummy , 
                                                                ref dummy // dummy placeholders 
                                                                ); 
                    if(GroupExists != 0){ 
                        SapModel.GroupDef.SetGroup(GroupName); 
                        ISapPlugin.Finish(0); 
                        return 0; 
                    } 

                    string iterationsStr = Interaction.InputBox("Enter Required Iterations :", "SAP2000 Input"); 
                    long Iterations = 3; 
                    long.TryParse(iterationsStr, out Iterations); 
                    SapModel.File.Save(); 

                    for(int i = 0; i < Iterations; i++ ) { 
                        SapModel.Analyze.RunAnalysis(); 
                        SapModel.SelectObj.ClearSelection(); 
                        SapModel.SelectObj.Group(GroupName); 
                        SapModel.DesignSteel.StartDesign(); 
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