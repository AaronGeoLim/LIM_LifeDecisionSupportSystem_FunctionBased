using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LifeDecisionSupportSystem_FunctionBased
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // --- Event handlers (only call functions) ---
        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            ProcessEvaluate();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        // --- Validation Module ---
        private bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        private bool IsNumeric(string input)
        {
            double tmp;
            return double.TryParse(input, out tmp);
        }

        // --- Financial Feasibility ---
        private string CheckAffordability(double budget, double cost)
        {
            if (budget <= 0) return "Critical";
            if (cost <= 0) return "Affordable";
            double ratio = budget / cost;
            if (ratio >= 1.0) return "Affordable";
            if (ratio >= 0.5) return "Not Affordable";
            return "Critical";
        }

        // --- Priority Score ---
        private int UrgencyWeight(string urgency)
        {
            switch (urgency)
            {
                case "High": return 3;
                case "Medium": return 2;
                default: return 1;
            }
        }

        private double ComputePriority(int importance, string urgency)
        {
            int weight = UrgencyWeight(urgency);
            // Normalize importance (1-10) to 0-1 and compute weighted score
            double normalizedImportance = Math.Max(1, Math.Min(10, importance)) / 10.0;
            return Math.Round(normalizedImportance * weight * 10, 1); // score 1-30 scaled
        }

        // --- Risk Evaluation ---
        private string EvaluateRisk(string riskLevel)
        {
            switch (riskLevel)
            {
                case "Low": return "Safe";
                case "Medium": return "Moderate";
                default: return "High Risk";
            }
        }

        // --- Decision Engine ---
        private string GenerateDecision(string affordability, double priorityScore, string riskEval)
        {
            // Basic decision rules combining affordability, priority and risk
            if (affordability == "Affordable" && priorityScore >= 15 && riskEval == "Safe") return "Proceed Immediately";
            if ((affordability == "Affordable" || affordability == "Not Affordable") && priorityScore >= 10 && riskEval != "High Risk") return "Proceed with Caution";
            if (priorityScore >= 8 && affordability != "Critical") return "Delay Decision";
            return "Not Recommended";
        }

        // --- Explanation Generator ---
        private string GenerateExplanation(string affordability, double priorityScore, string riskEval, string decision)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("Affordability: {0}. ", affordability);
            sb.AppendFormat("Priority Score: {0}. ", priorityScore);
            sb.AppendFormat("Risk: {0}. ", riskEval);
            switch (decision)
            {
                case "Proceed Immediately":
                    sb.Append("Conditions look favourable. Budget and priority align with low risk.");
                    break;
                case "Proceed with Caution":
                    sb.Append("Some concerns exist (cost or risk). Consider mitigation or phased approach.");
                    break;
                case "Delay Decision":
                    sb.Append("Not urgent enough or budget constraints. Re-evaluate later or save more.");
                    break;
                default:
                    sb.Append("Current recommendation is to avoid this decision based on the inputs.");
                    break;
            }
            return sb.ToString();
        }

        // --- Display Function ---
        private void DisplayResult(string affordability, double priorityScore, string riskEval, string decision, string explanation)
        {
            lblAffordability.Text = "Affordability: " + affordability;
            lblPriorityScore.Text = "Priority Score: " + priorityScore.ToString();
            lblRiskEvaluation.Text = "Risk Evaluation: " + riskEval;
            lblFinalDecision.Text = "Final Decision: " + decision;
            lblExplanation.Text = "Explanation: " + explanation;
        }

        // --- Reset ---
        private void ResetFields()
        {
            txtBudget.Text = string.Empty;
            txtEstimatedCost.Text = string.Empty;
            cmbUrgency.SelectedIndex = -1;
            cmbImportance.SelectedIndex = -1;
            cmbRisk.SelectedIndex = -1;
            lblAffordability.Text = string.Empty;
            lblPriorityScore.Text = string.Empty;
            lblRiskEvaluation.Text = string.Empty;
            lblFinalDecision.Text = string.Empty;
            lblExplanation.Text = string.Empty;
        }

        // --- Top-level evaluate process ---
        private void ProcessEvaluate()
        {
            // Validate inputs
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtEstimatedCost.Text) || cmbUrgency.SelectedIndex < 0 || cmbImportance.SelectedIndex < 0 || cmbRisk.SelectedIndex < 0)
            {
                MessageBox.Show("Please fill in all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsNumeric(txtBudget.Text) || !IsNumeric(txtEstimatedCost.Text))
            {
                MessageBox.Show("Budget and Estimated Cost must be numeric.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double budget = double.Parse(txtBudget.Text);
            double cost = double.Parse(txtEstimatedCost.Text);
            string urgency = cmbUrgency.SelectedItem.ToString();
            int importance = int.Parse(cmbImportance.SelectedItem.ToString());
            string risk = cmbRisk.SelectedItem.ToString();

            string affordability = CheckAffordability(budget, cost);
            double priorityScore = ComputePriority(importance, urgency);
            string riskEval = EvaluateRisk(risk);
            string decision = GenerateDecision(affordability, priorityScore, riskEval);
            string explanation = GenerateExplanation(affordability, priorityScore, riskEval, decision);

            DisplayResult(affordability, priorityScore, riskEval, decision, explanation);
        }
    }
}
