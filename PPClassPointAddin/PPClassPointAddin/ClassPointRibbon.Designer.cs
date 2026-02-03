namespace PPClassPointAddin
{
    partial class ClassPointRibbon : Microsoft.Office.Tools.Ribbon.RibbonBase
    {
        private System.ComponentModel.IContainer components = null;

        internal Microsoft.Office.Tools.Ribbon.RibbonTab tabClassPoint;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup grpAccount;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton bttnSignIn;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton bttnStartClass;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton bttnCloseClass;
        internal Microsoft.Office.Tools.Ribbon.RibbonLabel lblUserInfo;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup quizGrp;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton bttnAddQuiz;



        public ClassPointRibbon() : base(Globals.Factory.GetRibbonFactory())
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.tabClassPoint = this.Factory.CreateRibbonTab();
            this.grpAccount = this.Factory.CreateRibbonGroup();
            this.bttnSignIn = this.Factory.CreateRibbonButton();
            this.lblUserInfo = this.Factory.CreateRibbonLabel();
            this.bttnStartClass = this.Factory.CreateRibbonButton();
            this.btnCopyClassCode = this.Factory.CreateRibbonButton();
            this.bttnCloseClass = this.Factory.CreateRibbonButton();
            this.quizGrp = this.Factory.CreateRibbonGroup();
            this.bttnAddQuiz = this.Factory.CreateRibbonButton();
            this.tabClassPoint.SuspendLayout();
            this.grpAccount.SuspendLayout();
            this.quizGrp.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabClassPoint
            // 
            this.tabClassPoint.Groups.Add(this.grpAccount);
            this.tabClassPoint.Groups.Add(this.quizGrp);
            this.tabClassPoint.Label = "ClassPoint";
            this.tabClassPoint.Name = "tabClassPoint";
            // 
            // grpAccount
            // 
            this.grpAccount.Items.Add(this.bttnSignIn);
            this.grpAccount.Items.Add(this.lblUserInfo);
            this.grpAccount.Items.Add(this.bttnStartClass);
            this.grpAccount.Items.Add(this.btnCopyClassCode);
            this.grpAccount.Items.Add(this.bttnCloseClass);
            this.grpAccount.Label = "Teacher";
            this.grpAccount.Name = "grpAccount";
            // 
            // bttnSignIn
            // 
            this.bttnSignIn.Image = global::PPClassPointAddin.Properties.Resources.log_in;
            this.bttnSignIn.Label = "Sign In";
            this.bttnSignIn.Name = "bttnSignIn";
            this.bttnSignIn.ShowImage = true;
            this.bttnSignIn.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.bttnSignIn_Click);
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Label = "";
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Visible = false;
            // 
            // bttnStartClass
            // 
            this.bttnStartClass.Image = global::PPClassPointAddin.Properties.Resources.play;
            this.bttnStartClass.Label = "Start Class";
            this.bttnStartClass.Name = "bttnStartClass";
            this.bttnStartClass.ShowImage = true;
            this.bttnStartClass.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.bttnStartClass_Click);
            // 
            // btnCopyClassCode
            // 
            this.btnCopyClassCode.Label = "Copy Class Code";
            this.btnCopyClassCode.Name = "btnCopyClassCode";
            // 
            // bttnCloseClass
            // 
            this.bttnCloseClass.Image = global::PPClassPointAddin.Properties.Resources.close;
            this.bttnCloseClass.Label = "Close Class";
            this.bttnCloseClass.Name = "bttnCloseClass";
            this.bttnCloseClass.ShowImage = true;
            this.bttnCloseClass.Visible = false;
            this.bttnCloseClass.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.bttnCloseClass_Click);
            // 
            // quizGrp
            // 
            this.quizGrp.Items.Add(this.bttnAddQuiz);
            this.quizGrp.Label = "Interactive Quiz";
            this.quizGrp.Name = "quizGrp";
            this.quizGrp.Visible = false;
            // 
            // bttnAddQuiz
            // 
            this.bttnAddQuiz.Enabled = false;
            this.bttnAddQuiz.Image = global::PPClassPointAddin.Properties.Resources.uncertainty1;
            this.bttnAddQuiz.Label = "Multiple Choice";
            this.bttnAddQuiz.Name = "bttnAddQuiz";
            this.bttnAddQuiz.ShowImage = true;
            this.bttnAddQuiz.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.bttnAddQuiz_Click);
            // 
            // ClassPointRibbon
            // 
            this.Name = "ClassPointRibbon";
            this.RibbonType = "Microsoft.PowerPoint.Presentation";
            this.Tabs.Add(this.tabClassPoint);
            this.Load += new Microsoft.Office.Tools.Ribbon.RibbonUIEventHandler(this.ClassPointRibbon_Load);
            this.tabClassPoint.ResumeLayout(false);
            this.tabClassPoint.PerformLayout();
            this.grpAccount.ResumeLayout(false);
            this.grpAccount.PerformLayout();
            this.quizGrp.ResumeLayout(false);
            this.quizGrp.PerformLayout();
            this.ResumeLayout(false);

        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnCopyClassCode;
    }
}