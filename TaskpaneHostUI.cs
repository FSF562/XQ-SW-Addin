using System.Runtime.InteropServices;
using System.Windows.Forms;
using SolidWorks.Interop.sldworks;

namespace AngelSix.SolidWorks.BlankAddin
{
    [ProgId(TaskpaneIntegration.SWTASKPANE_PROGID)]
    public partial class TaskpaneHostUI : UserControl
    {
        public TaskpaneHostUI()
        {
            InitializeComponent();
        }

        private void MyButton_Click(object sender, System.EventArgs e)
        {
            SldWorks swApp;
            try
            {
                swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
            }
            catch
            {
                MessageBox.Show("未检测到运行中的SolidWorks！");
                return;
            }

            ModelDoc2 swModel = (ModelDoc2)swApp.ActiveDoc;
            if (swModel == null)
            {
                MessageBox.Show("没有打开的文档。");
                return;
            }

            SelectionMgr selMgr = (SelectionMgr)swModel.SelectionManager;
            int selCount = selMgr.GetSelectedObjectCount2(-1);

            if (selCount == 0)
            {
                MessageBox.Show("未选中任何面，请先在SW中选中面。");
                return;
            }

            int successCount = 0;
            for (int i = 1; i <= selCount; i++)
            {
                int selType = selMgr.GetSelectedObjectType3(i, -1);
                if (selType != 2)
                    continue;

                Face2 swFace = selMgr.GetSelectedObject6(i, -1) as Face2;
                if (swFace == null)
                    continue;

                Component2 swComp = selMgr.GetSelectedObjectsComponent4(i, -1) as Component2;
                ModelDoc2 compModel = swComp != null
                    ? (ModelDoc2)swComp.GetModelDoc2()
                    : swModel;
                if (compModel == null)
                    continue;

                object matPropObj = compModel.MaterialPropertyValues;
                double[] vMatProp;
                if (matPropObj == null)
                    vMatProp = new double[] { 0.5, 0.5, 0.5, 0.5, 0.89804, 0.89804, 0.5625, 0.0, 0.0 };
                else
                    vMatProp = (double[])matPropObj;

                vMatProp[0] = 1.0;
                vMatProp[1] = 0.0;
                vMatProp[2] = 0.0;

                swFace.SetMaterialPropertyValues2(vMatProp, 1, null);
                successCount++;
            }

            swModel.ClearSelection2(true);
            swModel.GraphicsRedraw2();
            MessageBox.Show($"完成：共处理 {successCount} 个面。");
        }

        private void MyButton2_Click(object sender, System.EventArgs e)
        {
            SldWorks swApp;
            try
            {
                swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
            }
            catch
            {
                MessageBox.Show("未检测到运行中的SolidWorks！");
                return;
            }

            ModelDoc2 swModel = (ModelDoc2)swApp.ActiveDoc;
            if (swModel == null)
            {
                MessageBox.Show("没有打开的文档。");
                return;
            }

            AssemblyDoc swAssy = swModel as AssemblyDoc;
            if (swAssy == null)
            {
                MessageBox.Show("当前文档不是装配体！");
                return;
            }

            SelectionMgr selMgr = (SelectionMgr)swModel.SelectionManager;
            int selCount = selMgr.GetSelectedObjectCount2(-1);

            if (selCount == 0)
            {
                MessageBox.Show("请先在SW中选中要固定的组件！");
                return;
            }

            swAssy.FixComponent();

            Component2 selComp = selMgr.GetSelectedObjectsComponent4(1, -1) as Component2;
            if (selComp != null)
            {
                string compName = selComp.Name2;
                MessageBox.Show("已固定组件：" + compName);
            }
            else
            {
                MessageBox.Show("固定完成！");
            }

            swModel.ClearSelection2(true);
            swModel.GraphicsRedraw2();
        }
    }
}