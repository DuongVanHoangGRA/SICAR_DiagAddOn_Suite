using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace DiagGen;

[DesignerGenerated]
public class FormSeq_Cat : Form
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("gpSeq_Cat")]
	private GroupBox _gpSeq_Cat;

	[CompilerGenerated]
	[AccessedThroughProperty("rbSeq_CatNo")]
	private RadioButton _rbSeq_CatNo;

	[CompilerGenerated]
	[AccessedThroughProperty("rbSeq_CatYes")]
	private RadioButton _rbSeq_CatYes;

	[CompilerGenerated]
	[AccessedThroughProperty("ButtonOK")]
	private Button _ButtonOK;

	[CompilerGenerated]
	[AccessedThroughProperty("ButtonCancel")]
	private Button _ButtonCancel;

	private FormMain GUIMain;

	internal virtual GroupBox gpSeq_Cat
	{
		[CompilerGenerated]
		get
		{
			return _gpSeq_Cat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_gpSeq_Cat = value;
		}
	}

	internal virtual RadioButton rbSeq_CatNo
	{
		[CompilerGenerated]
		get
		{
			return _rbSeq_CatNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rbSeq_CatNo = value;
		}
	}

	internal virtual RadioButton rbSeq_CatYes
	{
		[CompilerGenerated]
		get
		{
			return _rbSeq_CatYes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rbSeq_CatYes = value;
		}
	}

	internal virtual Button ButtonOK
	{
		[CompilerGenerated]
		get
		{
			return _ButtonOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ButtonOK = value;
		}
	}

	internal virtual Button ButtonCancel
	{
		[CompilerGenerated]
		get
		{
			return _ButtonCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ButtonCancel = value;
		}
	}

	public bool bSeq_CatNo => rbSeq_CatNo.Checked;

	public bool bSeq_CatYes => rbSeq_CatYes.Checked;

	public FormSeq_Cat()
	{
		Load += FormOptionen_Load;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this._gpSeq_Cat = new System.Windows.Forms.GroupBox();
		this._rbSeq_CatNo = new System.Windows.Forms.RadioButton();
		this._rbSeq_CatYes = new System.Windows.Forms.RadioButton();
		this._ButtonOK = new System.Windows.Forms.Button();
		this._ButtonCancel = new System.Windows.Forms.Button();
		this._gpSeq_Cat.SuspendLayout();
		base.SuspendLayout();
		this._gpSeq_Cat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._gpSeq_Cat.Controls.Add(this._rbSeq_CatNo);
		this._gpSeq_Cat.Controls.Add(this._rbSeq_CatYes);
		this._gpSeq_Cat.ForeColor = System.Drawing.SystemColors.HotTrack;
		this._gpSeq_Cat.Location = new System.Drawing.Point(17, 12);
		this._gpSeq_Cat.Name = "gpSeq_Cat";
		this._gpSeq_Cat.Size = new System.Drawing.Size(148, 70);
		this._gpSeq_Cat.TabIndex = 6;
		this._gpSeq_Cat.TabStop = false;
		this._gpSeq_Cat.Text = "Generate Seq_Category";
		this._rbSeq_CatNo.AutoSize = true;
		this._rbSeq_CatNo.Checked = true;
		this._rbSeq_CatNo.ForeColor = System.Drawing.SystemColors.Desktop;
		this._rbSeq_CatNo.Location = new System.Drawing.Point(6, 19);
		this._rbSeq_CatNo.Name = "rbSeq_CatNo";
		this._rbSeq_CatNo.Size = new System.Drawing.Size(39, 17);
		this._rbSeq_CatNo.TabIndex = 0;
		this._rbSeq_CatNo.TabStop = true;
		this._rbSeq_CatNo.Text = "No";
		this._rbSeq_CatNo.UseVisualStyleBackColor = true;
		this._rbSeq_CatYes.AutoSize = true;
		this._rbSeq_CatYes.ForeColor = System.Drawing.SystemColors.Desktop;
		this._rbSeq_CatYes.Location = new System.Drawing.Point(6, 42);
		this._rbSeq_CatYes.Name = "rbSeq_CatYes";
		this._rbSeq_CatYes.Size = new System.Drawing.Size(43, 17);
		this._rbSeq_CatYes.TabIndex = 1;
		this._rbSeq_CatYes.Text = "Yes";
		this._rbSeq_CatYes.UseVisualStyleBackColor = true;
		this._ButtonOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._ButtonOK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._ButtonOK.FlatAppearance.MouseDownBackColor = System.Drawing.Color.PaleTurquoise;
		this._ButtonOK.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._ButtonOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._ButtonOK.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
		this._ButtonOK.Location = new System.Drawing.Point(252, 19);
		this._ButtonOK.Name = "ButtonOK";
		this._ButtonOK.Size = new System.Drawing.Size(75, 23);
		this._ButtonOK.TabIndex = 2;
		this._ButtonOK.Text = "Save";
		this._ButtonOK.UseVisualStyleBackColor = true;
		this._ButtonCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._ButtonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._ButtonCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.PaleTurquoise;
		this._ButtonCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._ButtonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._ButtonCancel.Location = new System.Drawing.Point(171, 19);
		this._ButtonCancel.Name = "ButtonCancel";
		this._ButtonCancel.Size = new System.Drawing.Size(75, 23);
		this._ButtonCancel.TabIndex = 3;
		this._ButtonCancel.Text = "Abort";
		this._ButtonCancel.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(362, 130);
		base.ControlBox = false;
		base.Controls.Add(this._ButtonOK);
		base.Controls.Add(this._ButtonCancel);
		base.Controls.Add(this._gpSeq_Cat);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.Name = "FormSeq_Cat";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Seq_Cat";
		this._gpSeq_Cat.ResumeLayout(false);
		this._gpSeq_Cat.PerformLayout();
		base.ResumeLayout(false);
	}

	private void FormOptionen_Load(object sender, EventArgs e)
	{
		ToolTip toolTip = new ToolTip();
		toolTip.AutoPopDelay = 5000;
		toolTip.InitialDelay = 1000;
		toolTip.ReshowDelay = 500;
		toolTip.ShowAlways = true;
		toolTip.SetToolTip(gpSeq_Cat, "Please check if you want to generate Seq_Category DB955");
		GUIMain = Owner as FormMain;
		if (GUIMain != null)
		{
			rbSeq_CatNo.Checked = GUIMain.bSeq_CatNo;
			rbSeq_CatYes.Checked = GUIMain.bSeq_CatYes;
		}
	}

	private void RichTextBoxStatus_TextChanged(object sender, EventArgs e)
	{
	}
}
