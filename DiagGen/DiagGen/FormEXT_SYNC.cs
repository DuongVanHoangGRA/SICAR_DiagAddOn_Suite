using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace DiagGen;

[DesignerGenerated]
public class FormEXT_SYNC : Form
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("gpEXT_SYNC")]
	private GroupBox _gpEXT_SYNC;

	[CompilerGenerated]
	[AccessedThroughProperty("rbEXT_SYNCNo")]
	private RadioButton _rbEXT_SYNCNo;

	[CompilerGenerated]
	[AccessedThroughProperty("rbEXT_SYNCYes")]
	private RadioButton _rbEXT_SYNCYes;

	[CompilerGenerated]
	[AccessedThroughProperty("ButtonOK")]
	private Button _ButtonOK;

	[CompilerGenerated]
	[AccessedThroughProperty("ButtonCancel")]
	private Button _ButtonCancel;

	private FormMain GUIMain;

	internal virtual GroupBox gpEXT_SYNC
	{
		[CompilerGenerated]
		get
		{
			return _gpEXT_SYNC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_gpEXT_SYNC = value;
		}
	}

	internal virtual RadioButton rbEXT_SYNCNo
	{
		[CompilerGenerated]
		get
		{
			return _rbEXT_SYNCNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rbEXT_SYNCNo = value;
		}
	}

	internal virtual RadioButton rbEXT_SYNCYes
	{
		[CompilerGenerated]
		get
		{
			return _rbEXT_SYNCYes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rbEXT_SYNCYes = value;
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

	public bool bEXT_SYNCNo => rbEXT_SYNCNo.Checked;

	public bool bEXT_SYNCYes => rbEXT_SYNCYes.Checked;

	public FormEXT_SYNC()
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
		this._gpEXT_SYNC = new System.Windows.Forms.GroupBox();
		this._rbEXT_SYNCNo = new System.Windows.Forms.RadioButton();
		this._rbEXT_SYNCYes = new System.Windows.Forms.RadioButton();
		this._ButtonOK = new System.Windows.Forms.Button();
		this._ButtonCancel = new System.Windows.Forms.Button();
		this._gpEXT_SYNC.SuspendLayout();
		base.SuspendLayout();
		this._gpEXT_SYNC.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._gpEXT_SYNC.Controls.Add(this._rbEXT_SYNCNo);
		this._gpEXT_SYNC.Controls.Add(this._rbEXT_SYNCYes);
		this._gpEXT_SYNC.ForeColor = System.Drawing.SystemColors.HotTrack;
		this._gpEXT_SYNC.Location = new System.Drawing.Point(17, 12);
		this._gpEXT_SYNC.Name = "gpEXT_SYNC";
		this._gpEXT_SYNC.Size = new System.Drawing.Size(148, 70);
		this._gpEXT_SYNC.TabIndex = 6;
		this._gpEXT_SYNC.TabStop = false;
		this._gpEXT_SYNC.Text = "Generate EXT_SYNC";
		this._rbEXT_SYNCNo.AutoSize = true;
		this._rbEXT_SYNCNo.Checked = true;
		this._rbEXT_SYNCNo.ForeColor = System.Drawing.SystemColors.Desktop;
		this._rbEXT_SYNCNo.Location = new System.Drawing.Point(6, 19);
		this._rbEXT_SYNCNo.Name = "rbEXT_SYNCNo";
		this._rbEXT_SYNCNo.Size = new System.Drawing.Size(39, 17);
		this._rbEXT_SYNCNo.TabIndex = 0;
		this._rbEXT_SYNCNo.TabStop = true;
		this._rbEXT_SYNCNo.Text = "No";
		this._rbEXT_SYNCNo.UseVisualStyleBackColor = true;
		this._rbEXT_SYNCYes.AutoSize = true;
		this._rbEXT_SYNCYes.ForeColor = System.Drawing.SystemColors.Desktop;
		this._rbEXT_SYNCYes.Location = new System.Drawing.Point(6, 42);
		this._rbEXT_SYNCYes.Name = "rbEXT_SYNCYes";
		this._rbEXT_SYNCYes.Size = new System.Drawing.Size(43, 17);
		this._rbEXT_SYNCYes.TabIndex = 1;
		this._rbEXT_SYNCYes.Text = "Yes";
		this._rbEXT_SYNCYes.UseVisualStyleBackColor = true;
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
		base.Controls.Add(this._gpEXT_SYNC);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.Name = "FormEXT_SYNC";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "EXT_SYNC";
		this._gpEXT_SYNC.ResumeLayout(false);
		this._gpEXT_SYNC.PerformLayout();
		base.ResumeLayout(false);
	}

	private void FormOptionen_Load(object sender, EventArgs e)
	{
		ToolTip toolTip = new ToolTip();
		toolTip.AutoPopDelay = 5000;
		toolTip.InitialDelay = 1000;
		toolTip.ReshowDelay = 500;
		toolTip.ShowAlways = true;
		toolTip.SetToolTip(gpEXT_SYNC, "Please check if you want to generate EXT_SYNC crossreference information");
		GUIMain = Owner as FormMain;
		if (GUIMain != null)
		{
			rbEXT_SYNCNo.Checked = GUIMain.bEXT_SYNCNo;
			rbEXT_SYNCYes.Checked = GUIMain.bEXT_SYNCYes;
		}
	}

	private void RichTextBoxStatus_TextChanged(object sender, EventArgs e)
	{
	}
}
