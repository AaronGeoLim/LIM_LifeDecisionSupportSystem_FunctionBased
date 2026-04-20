namespace LifeDecisionSupportSystem_FunctionBased
{
    partial class Form1
    {
        // Designer controls
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.TextBox txtBudget;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.TextBox txtEstimatedCost;
        private System.Windows.Forms.Label lblUrgency;
        private System.Windows.Forms.ComboBox cmbUrgency;
        private System.Windows.Forms.Label lblImportance;
        private System.Windows.Forms.ComboBox cmbImportance;
        private System.Windows.Forms.Label lblRisk;
        private System.Windows.Forms.ComboBox cmbRisk;
        private System.Windows.Forms.Button btnEvaluate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblAffordability;
        private System.Windows.Forms.Label lblPriorityScore;
        private System.Windows.Forms.Label lblRiskEvaluation;
        private System.Windows.Forms.Label lblFinalDecision;
        private System.Windows.Forms.Label lblExplanation;

        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "Life Decision Support System";

            // Controls
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblBudget = new System.Windows.Forms.Label();
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.lblCost = new System.Windows.Forms.Label();
            this.txtEstimatedCost = new System.Windows.Forms.TextBox();
            this.lblUrgency = new System.Windows.Forms.Label();
            this.cmbUrgency = new System.Windows.Forms.ComboBox();
            this.lblImportance = new System.Windows.Forms.Label();
            this.cmbImportance = new System.Windows.Forms.ComboBox();
            this.lblRisk = new System.Windows.Forms.Label();
            this.cmbRisk = new System.Windows.Forms.ComboBox();

            this.btnEvaluate = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();

            this.lblAffordability = new System.Windows.Forms.Label();
            this.lblPriorityScore = new System.Windows.Forms.Label();
            this.lblRiskEvaluation = new System.Windows.Forms.Label();
            this.lblFinalDecision = new System.Windows.Forms.Label();
            this.lblExplanation = new System.Windows.Forms.Label();

            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 25);
            this.lblTitle.Text = "Life Decision Support System";

            // Budget
            this.lblBudget.AutoSize = true;
            this.lblBudget.Location = new System.Drawing.Point(20, 60);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(42, 15);
            this.lblBudget.Text = "Budget:";
            this.txtBudget.Location = new System.Drawing.Point(140, 57);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(150, 23);

            // Estimated Cost
            this.lblCost.AutoSize = true;
            this.lblCost.Location = new System.Drawing.Point(20, 95);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(82, 15);
            this.lblCost.Text = "Estimated Cost:";
            this.txtEstimatedCost.Location = new System.Drawing.Point(140, 92);
            this.txtEstimatedCost.Name = "txtEstimatedCost";
            this.txtEstimatedCost.Size = new System.Drawing.Size(150, 23);

            // Urgency
            this.lblUrgency.AutoSize = true;
            this.lblUrgency.Location = new System.Drawing.Point(20, 130);
            this.lblUrgency.Name = "lblUrgency";
            this.lblUrgency.Size = new System.Drawing.Size(48, 15);
            this.lblUrgency.Text = "Urgency:";
            this.cmbUrgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrgency.Location = new System.Drawing.Point(140, 127);
            this.cmbUrgency.Name = "cmbUrgency";
            this.cmbUrgency.Size = new System.Drawing.Size(150, 23);
            this.cmbUrgency.Items.AddRange(new object[] { "Low", "Medium", "High" });

            // Importance
            this.lblImportance.AutoSize = true;
            this.lblImportance.Location = new System.Drawing.Point(20, 165);
            this.lblImportance.Name = "lblImportance";
            this.lblImportance.Size = new System.Drawing.Size(63, 15);
            this.lblImportance.Text = "Importance:";
            this.cmbImportance.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbImportance.Location = new System.Drawing.Point(140, 162);
            this.cmbImportance.Name = "cmbImportance";
            this.cmbImportance.Size = new System.Drawing.Size(150, 23);

            // Risk
            this.lblRisk.AutoSize = true;
            this.lblRisk.Location = new System.Drawing.Point(20, 200);
            this.lblRisk.Name = "lblRisk";
            this.lblRisk.Size = new System.Drawing.Size(33, 15);
            this.lblRisk.Text = "Risk:";
            this.cmbRisk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRisk.Location = new System.Drawing.Point(140, 197);
            this.cmbRisk.Name = "cmbRisk";
            this.cmbRisk.Size = new System.Drawing.Size(150, 23);
            this.cmbRisk.Items.AddRange(new object[] { "Low", "Medium", "High" });

            // Buttons
            this.btnEvaluate.Location = new System.Drawing.Point(20, 240);
            this.btnEvaluate.Name = "btnEvaluate";
            this.btnEvaluate.Size = new System.Drawing.Size(120, 30);
            this.btnEvaluate.Text = "Evaluate";
            this.btnEvaluate.Click += new System.EventHandler(this.btnEvaluate_Click);

            this.btnReset.Location = new System.Drawing.Point(170, 240);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 30);
            this.btnReset.Text = "Reset";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            // Result labels
            this.lblAffordability.AutoSize = true;
            this.lblAffordability.Location = new System.Drawing.Point(360, 60);
            this.lblAffordability.Name = "lblAffordability";
            this.lblAffordability.Size = new System.Drawing.Size(0, 15);

            this.lblPriorityScore.AutoSize = true;
            this.lblPriorityScore.Location = new System.Drawing.Point(360, 95);
            this.lblPriorityScore.Name = "lblPriorityScore";
            this.lblPriorityScore.Size = new System.Drawing.Size(0, 15);

            this.lblRiskEvaluation.AutoSize = true;
            this.lblRiskEvaluation.Location = new System.Drawing.Point(360, 130);
            this.lblRiskEvaluation.Name = "lblRiskEvaluation";
            this.lblRiskEvaluation.Size = new System.Drawing.Size(0, 15);

            this.lblFinalDecision.AutoSize = true;
            this.lblFinalDecision.Location = new System.Drawing.Point(360, 165);
            this.lblFinalDecision.Name = "lblFinalDecision";
            this.lblFinalDecision.Size = new System.Drawing.Size(0, 15);

            this.lblExplanation.AutoSize = true;
            this.lblExplanation.Location = new System.Drawing.Point(360, 200);
            this.lblExplanation.MaximumSize = new System.Drawing.Size(400, 0);
            this.lblExplanation.Name = "lblExplanation";
            this.lblExplanation.Size = new System.Drawing.Size(0, 15);

            // Add controls to form
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblBudget);
            this.Controls.Add(this.txtBudget);
            this.Controls.Add(this.lblCost);
            this.Controls.Add(this.txtEstimatedCost);
            this.Controls.Add(this.lblUrgency);
            this.Controls.Add(this.cmbUrgency);
            this.Controls.Add(this.lblImportance);
            this.Controls.Add(this.cmbImportance);
            this.Controls.Add(this.lblRisk);
            this.Controls.Add(this.cmbRisk);
            this.Controls.Add(this.btnEvaluate);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.lblAffordability);
            this.Controls.Add(this.lblPriorityScore);
            this.Controls.Add(this.lblRiskEvaluation);
            this.Controls.Add(this.lblFinalDecision);
            this.Controls.Add(this.lblExplanation);
        }

        #endregion
    }
}

