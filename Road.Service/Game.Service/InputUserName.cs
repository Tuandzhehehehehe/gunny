using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bussiness;

namespace Game.Service;

public class InputUserName : Form
{
	private IContainer components = null;

	private Button btn_Ok;

	public TextBox txtUserName;

	public Label label1;

	private Label labelCheckUsername;

	private Timer TimeCheckUserName;

	public string Username { get; private set; }

	public InputUserName()
	{
		InitializeComponent();
		base.AcceptButton = btn_Ok;
		base.StartPosition = FormStartPosition.CenterScreen;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		labelCheckUsername.Text = "";
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		if (CheckUserName())
		{
			Username = txtUserName.Text;
			base.DialogResult = DialogResult.OK;
			Close();
		}
	}

	private void txtUsername_KeyDown(object sender, KeyEventArgs e)
	{
		bool flag = CheckUserName();
		if (e.KeyCode == Keys.Return && flag)
		{
			Username = txtUserName.Text;
			e.SuppressKeyPress = true;
			base.DialogResult = DialogResult.OK;
			Close();
		}
	}

	private void UsernameCheckTimer_Tick(object sender, EventArgs e)
	{
		if (txtUserName.Text != null)
		{
			if (CheckUserName())
			{
				labelCheckUsername.ForeColor = Color.Green;
				labelCheckUsername.Text = "Tài khoản OK";
			}
			else
			{
				labelCheckUsername.ForeColor = Color.Red;
				labelCheckUsername.Text = "Không tim thấy tài khoản nào!";
			}
		}
	}

	private bool CheckUserName()
	{
		using PlayerBussiness playerBussiness = new PlayerBussiness();
		string text = playerBussiness.Find_Username_ByUserName(txtUserName.Text);
		if (text != null)
		{
			return true;
		}
		return false;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		this.txtUserName = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.btn_Ok = new System.Windows.Forms.Button();
		this.labelCheckUsername = new System.Windows.Forms.Label();
		this.TimeCheckUserName = new System.Windows.Forms.Timer(this.components);
		base.SuspendLayout();
		this.txtUserName.Font = new System.Drawing.Font("Arial Black", 11f, System.Drawing.FontStyle.Bold);
		this.txtUserName.Location = new System.Drawing.Point(173, 25);
		this.txtUserName.Name = "txtUserName";
		this.txtUserName.Size = new System.Drawing.Size(197, 28);
		this.txtUserName.TabIndex = 0;
		this.txtUserName.KeyDown += new System.Windows.Forms.KeyEventHandler(txtUsername_KeyDown);
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Arial Black", 11f, System.Drawing.FontStyle.Bold);
		this.label1.Location = new System.Drawing.Point(12, 28);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(155, 22);
		this.label1.TabIndex = 1;
		this.label1.Text = "Nhập UserName :";
		this.btn_Ok.AutoSize = true;
		this.btn_Ok.Font = new System.Drawing.Font("Arial Black", 11f, System.Drawing.FontStyle.Bold);
		this.btn_Ok.Location = new System.Drawing.Point(306, 62);
		this.btn_Ok.Name = "btn_Ok";
		this.btn_Ok.Size = new System.Drawing.Size(64, 32);
		this.btn_Ok.TabIndex = 2;
		this.btn_Ok.Text = "OK";
		this.btn_Ok.UseVisualStyleBackColor = true;
		this.btn_Ok.Click += new System.EventHandler(btnOK_Click);
		this.labelCheckUsername.AutoSize = true;
		this.labelCheckUsername.Font = new System.Drawing.Font("Arial Black", 9f, System.Drawing.FontStyle.Bold);
		this.labelCheckUsername.Location = new System.Drawing.Point(32, 79);
		this.labelCheckUsername.Name = "labelCheckUsername";
		this.labelCheckUsername.Size = new System.Drawing.Size(117, 17);
		this.labelCheckUsername.TabIndex = 3;
		this.labelCheckUsername.Text = "CheckUserName";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(382, 105);
		base.Controls.Add(this.labelCheckUsername);
		base.Controls.Add(this.btn_Ok);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.txtUserName);
		base.Name = "InputUserName";
		this.Text = "InputUserName";
		base.ResumeLayout(false);
		base.PerformLayout();
		this.TimeCheckUserName.Enabled = true;
		this.TimeCheckUserName.Interval = 500;
		this.TimeCheckUserName.Tick += new System.EventHandler(UsernameCheckTimer_Tick);
	}
}
