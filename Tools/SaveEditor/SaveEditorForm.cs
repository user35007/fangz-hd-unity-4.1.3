using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FangzHDSaveEditor
{
	public sealed class EditorForm : Form
	{
		private const string AppTitle = "Fangz HD Save Editor";

		// NewWarehouseViewController in MainMenu.unity wires up exactly this many
		// EquippedWeaponSlot objects, and the game's selector shows no more.
		private const int EquippedWeaponSlotLimit = 5;

		private static readonly string[] LevelNames = new string[]
		{
			"0 · SUBURBIA", "1 · DOWNTOWN", "2 · VAMPTASIA", "3 · SUBWAY",
			"4 · VAMP ST.", "5 · SUBWAY", "6 · JUNKYARD", "7 · SUBWAY",
			"8 · CEMETERY", "9 · CASTLE"
		};

		// WeaponName enum order. Nada is only offered for "weapon in hand".
		private static readonly string[] WeaponLabels = new string[]
		{
			"Bat", "Club", "Sword", "Katana", "Axe", "Tweets", "Bowl",
			"Shotgun", "Machine gun", "Minigun", "Chainsaw", "Flamethrower",
			"Plasma gun", "Lightsaber", "Bazooka", "Pistol", "Revolver",
			"Nada (unarmed)"
		};

		private static readonly string[] AchievementKeys = new string[]
		{
			"ACHFK", "ACHVB", "ACHVS", "ACHNS", "ACHNM", "ACHBB", "ACHRE",
			"ACHZE", "ACHFL", "ACHBH", "ACHMOS", "ACHFMS", "ACHMRSS",
			"ACHMVA", "ACHPTO", "ACHSTW", "ACHOT", "ACHJIT"
		};

		private static readonly string[] AchievementLabels = new string[]
		{
			"First Kill", "Vampire Beater", "Vampire Slayer", "Ninja Style",
			"Ninja Master", "Bone Basher", "Roast 'Em", "Zen", "Flow",
			"Big Heart", "Man of Steel", "Five Minute Stint", "Mrs. Sullivan",
			"MVA", "Putting Trash Out", "Saved the World", "Overtime",
			"Just in Time"
		};

		private sealed class GridUi
		{
			public GroupBox Box;
			public DataGridView Grid;
			public Button Add;
			public Button Remove;
			public bool Equipped;
		}

		private sealed class OwnedSlot
		{
			public int Weapon;
			public int Level;
			public int Ammo;
		}

		private readonly string mInitialPath;
		private readonly ToolTip mTips = new ToolTip();
		private readonly Dictionary<string, NumericUpDown> mIntFields = new Dictionary<string, NumericUpDown>(StringComparer.Ordinal);
		private readonly Dictionary<string, NumericUpDown> mFloatFields = new Dictionary<string, NumericUpDown>(StringComparer.Ordinal);
		private readonly Dictionary<string, CheckBox> mBoolFields = new Dictionary<string, CheckBox>(StringComparer.Ordinal);
		private readonly Dictionary<string, TextBox> mTextFields = new Dictionary<string, TextBox>(StringComparer.Ordinal);
		private readonly Dictionary<string, ComboBox> mComboFields = new Dictionary<string, ComboBox>(StringComparer.Ordinal);
		private readonly Dictionary<string, string> mDefaults = new Dictionary<string, string>(StringComparer.Ordinal);
		private readonly Dictionary<string, string> mBaseline = new Dictionary<string, string>(StringComparer.Ordinal);
		private readonly List<CheckBox> mAchievementBoxes = new List<CheckBox>();

		private SaveFile mProfile;
		private string mPath;
		private DateTime mLoadedWriteTimeUtc;
		private long mLoadedLength;
		private bool mLoading;
		private bool mDirty;
		private int mInvalidChecksums;

		private TabControl mTabs;
		private TextBox mPathBox;
		private Label mHeaderStatus;
		private ToolStripStatusLabel mStatusKeys;
		private ToolStripStatusLabel mStatusDirty;
		private Panel mResetPanel;
		private Button mSaveButton;

		private GridUi mOwnedGrid;
		private GridUi mEquippedGrid;
		private ComboBox mWeaponCombo;
		private NumericUpDown mStrength;
		private NumericUpDown mStamina;
		private NumericUpDown mFirepower;
		private NumericUpDown mSpeed;
		private NumericUpDown mUnspent;
		private Label mDerived;
		private TextBox mVersionBox;
		private DataGridView mRawGrid;
		private CheckBox mRawShowTech;
		private TextBox mRawFilter;
		private List<OwnedSlot> mLoadedOwned = new List<OwnedSlot>();
		private List<int> mLoadedEquipped = new List<int>();
		private int mMaxOwnedIndex = -1;
		private int mMaxEquippedIndex = -1;

		public EditorForm(string initialPath)
		{
			mInitialPath = initialPath;
			Text = AppTitle;
			Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
			AutoScaleMode = AutoScaleMode.Dpi;
			ClientSize = new Size(1080, 800);
			MinimumSize = new Size(920, 660);
			StartPosition = FormStartPosition.CenterScreen;
			try
			{
				Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
			}
			catch
			{
			}
			BuildUi();
			FormClosing += OnFormClosing;
		}

		protected override void OnShown(EventArgs e)
		{
			base.OnShown(e);
			string path = mInitialPath;
			if (string.IsNullOrEmpty(path))
			{
				path = FindDefaultSave();
			}
			if (!string.IsNullOrEmpty(path) && File.Exists(path))
			{
				ReloadProfile(path, false);
			}
			else
			{
				SetNoProfile();
			}
		}

		private void BuildUi()
		{
			MenuStrip menu = BuildMenu();

			TableLayoutPanel header = new TableLayoutPanel();
			header.Dock = DockStyle.Top;
			header.Height = 84;
			header.ColumnCount = 3;
			header.RowCount = 2;
			header.Padding = new Padding(10, 8, 10, 4);
			header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
			header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
			header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			header.RowStyles.Add(new RowStyle(SizeType.AutoSize));

			Label pathLabel = new Label();
			pathLabel.Text = "Profile:";
			pathLabel.AutoSize = true;
			pathLabel.Anchor = AnchorStyles.Left;
			pathLabel.Margin = new Padding(3, 7, 6, 3);
			header.Controls.Add(pathLabel, 0, 0);

			mPathBox = new TextBox();
			mPathBox.ReadOnly = true;
			mPathBox.Dock = DockStyle.Fill;
			mPathBox.BackColor = Color.White;
			mPathBox.Margin = new Padding(3, 3, 6, 3);
			header.Controls.Add(mPathBox, 1, 0);

			Button open = new Button();
			open.Text = "Open…";
			open.Width = 92;
			open.Height = 26;
			open.Anchor = AnchorStyles.Right;
			open.Click += delegate { OpenFile(); };
			header.Controls.Add(open, 2, 0);

			mHeaderStatus = new Label();
			mHeaderStatus.AutoSize = false;
			mHeaderStatus.AutoEllipsis = true;
			mHeaderStatus.Dock = DockStyle.Fill;
			mHeaderStatus.TextAlign = ContentAlignment.MiddleLeft;
			mHeaderStatus.ForeColor = Color.FromArgb(80, 80, 80);
			mHeaderStatus.Margin = new Padding(3, 6, 6, 0);
			header.Controls.Add(mHeaderStatus, 0, 1);
			header.SetColumnSpan(mHeaderStatus, 2);

			mSaveButton = new Button();
			mSaveButton.Text = "Save profile";
			mSaveButton.Width = 122;
			mSaveButton.Height = 30;
			mSaveButton.Anchor = AnchorStyles.Right;
			mSaveButton.Font = new Font(Font, FontStyle.Bold);
			mSaveButton.Click += delegate { SaveProfile(false); };
			mSaveButton.Enabled = false;
			header.Controls.Add(mSaveButton, 2, 1);

			mResetPanel = new Panel();
			mResetPanel.Dock = DockStyle.Top;
			mResetPanel.Height = 34;
			mResetPanel.BackColor = Color.FromArgb(255, 243, 205);
			mResetPanel.Visible = false;
			Label resetLabel = new Label();
			resetLabel.Dock = DockStyle.Fill;
			resetLabel.TextAlign = ContentAlignment.MiddleLeft;
			resetLabel.ForeColor = Color.FromArgb(102, 77, 3);
			resetLabel.Padding = new Padding(10, 0, 0, 0);
			resetLabel.Text = "A reset marker (FangzHD.reset) is present. The game will erase this profile at its next launch.";
			mResetPanel.Controls.Add(resetLabel);
			Button clearReset = new Button();
			clearReset.Text = "Delete marker";
			clearReset.Width = 110;
			clearReset.Dock = DockStyle.Right;
			clearReset.Click += delegate { DeleteResetMarker(); };
			mResetPanel.Controls.Add(clearReset);

			mTabs = new TabControl();
			mTabs.Dock = DockStyle.Fill;
			mTabs.Enabled = false;
			BuildTabs();

			StatusStrip status = new StatusStrip();
			mStatusKeys = new ToolStripStatusLabel();
			mStatusKeys.Spring = true;
			mStatusKeys.TextAlign = ContentAlignment.MiddleLeft;
			mStatusDirty = new ToolStripStatusLabel();
			mStatusDirty.Text = "No profile loaded";
			status.Items.Add(mStatusKeys);
			status.Items.Add(mStatusDirty);

			// Docking is applied from the end of Controls backwards, so the
			// fill control is added first and the top bars last.
			Controls.Add(mTabs);
			Controls.Add(status);
			Controls.Add(mResetPanel);
			Controls.Add(header);
			Controls.Add(menu);
			MainMenuStrip = menu;
		}

		private MenuStrip BuildMenu()
		{
			MenuStrip menu = new MenuStrip();

			ToolStripMenuItem file = new ToolStripMenuItem("&File");
			ToolStripMenuItem open = new ToolStripMenuItem("&Open…", null, delegate { OpenFile(); });
			open.ShortcutKeys = Keys.Control | Keys.O;
			ToolStripMenuItem reload = new ToolStripMenuItem("&Reload from disk", null, delegate { ReloadProfile(mPath, true); });
			reload.ShortcutKeys = Keys.F5;
			ToolStripMenuItem save = new ToolStripMenuItem("&Save", null, delegate { SaveProfile(false); });
			save.ShortcutKeys = Keys.Control | Keys.S;
			ToolStripMenuItem saveAs = new ToolStripMenuItem("Save &as…", null, delegate { SaveProfile(true); });
			saveAs.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
			ToolStripMenuItem backup = new ToolStripMenuItem("Open game &backup (.bak)", null, delegate { OpenBackup(); });
			ToolStripMenuItem exit = new ToolStripMenuItem("E&xit", null, delegate { Close(); });
			file.DropDownItems.Add(open);
			file.DropDownItems.Add(reload);
			file.DropDownItems.Add(new ToolStripSeparator());
			file.DropDownItems.Add(save);
			file.DropDownItems.Add(saveAs);
			file.DropDownItems.Add(new ToolStripSeparator());
			file.DropDownItems.Add(backup);
			file.DropDownItems.Add(new ToolStripSeparator());
			file.DropDownItems.Add(exit);

			ToolStripMenuItem tools = new ToolStripMenuItem("&Tools");
			ToolStripMenuItem verify = new ToolStripMenuItem("&Verify all checksums", null, delegate { VerifyChecksums(); });
			ToolStripMenuItem repair = new ToolStripMenuItem("&Repair invalid checksums", null, delegate { RepairChecksums(); });
			ToolStripMenuItem marker = new ToolStripMenuItem("Delete reset &marker", null, delegate { DeleteResetMarker(); });
			tools.DropDownItems.Add(verify);
			tools.DropDownItems.Add(repair);
			tools.DropDownItems.Add(new ToolStripSeparator());
			tools.DropDownItems.Add(marker);

			ToolStripMenuItem help = new ToolStripMenuItem("&Help");
			help.DropDownItems.Add(new ToolStripMenuItem("&About", null, delegate { ShowAbout(); }));

			menu.Items.Add(file);
			menu.Items.Add(tools);
			menu.Items.Add(help);
			return menu;
		}

		private TabPage NewTab(string title)
		{
			TabPage page = new TabPage(title);
			page.BackColor = SystemColors.Control;
			mTabs.TabPages.Add(page);
			return page;
		}

		private TableLayoutPanel NewPageTable(TabPage page)
		{
			Panel scroll = new Panel();
			scroll.Dock = DockStyle.Fill;
			scroll.AutoScroll = true;
			scroll.BackColor = SystemColors.Control;
			page.Controls.Add(scroll);

			TableLayoutPanel table = new TableLayoutPanel();
			table.Dock = DockStyle.Top;
			table.AutoSize = false;
			table.ColumnCount = 1;
			table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			table.Margin = new Padding(0);
			table.Padding = new Padding(10, 10, 10, 10);
			table.BackColor = SystemColors.Control;
			scroll.Controls.Add(table);

			EventHandler fit = delegate
			{
				int width = Math.Max(400, scroll.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
				table.Width = width;
				int height = Math.Max(1, table.GetPreferredSize(new Size(width, 0)).Height);
				if (table.Height != height)
				{
					table.Height = height;
				}
			};
			scroll.SizeChanged += fit;
			table.Layout += delegate { fit(null, EventArgs.Empty); };
			fit(null, EventArgs.Empty);
			return table;
		}

		private GroupBox NewGroup(string title)
		{
			GroupBox group = new GroupBox();
			group.Text = title;
			group.Dock = DockStyle.Top;
			group.AutoSize = true;
			group.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			group.Padding = new Padding(10, 6, 10, 10);
			group.Margin = new Padding(0, 0, 0, 10);
			return group;
		}

		private void AddGroup(TableLayoutPanel table, GroupBox group)
		{
			int row = table.RowCount;
			table.RowCount = row + 1;
			table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			table.Controls.Add(group, 0, row);
		}

		private TableLayoutPanel NewFieldTable(GroupBox group)
		{
			TableLayoutPanel table = new TableLayoutPanel();
			table.Dock = DockStyle.Top;
			table.AutoSize = true;
			table.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			table.ColumnCount = 4;
			table.Margin = new Padding(0);
			table.Padding = new Padding(0);
			table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170f));
			table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190f));
			table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			group.Controls.Add(table);
			return table;
		}

		private void AddCell(TableLayoutPanel table, int column, int row, string label, Control control)
		{
			if (label != null)
			{
				Label text = new Label();
				text.Text = label;
				text.AutoSize = true;
				text.Anchor = AnchorStyles.Left;
				text.Margin = new Padding(3, 7, 6, 3);
				table.Controls.Add(text, column, row);
			}
			if (control != null)
			{
				control.Anchor = AnchorStyles.Left;
				control.Margin = new Padding(3, 3, 9, 3);
				table.Controls.Add(control, column + 1, row);
			}
		}

		private void AddPairRow(TableLayoutPanel table, string label1, Control control1, string label2, Control control2)
		{
			int row = table.RowCount;
			table.RowCount = row + 1;
			table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			AddCell(table, 0, row, label1, control1);
			if (control2 != null)
			{
				AddCell(table, 2, row, label2, control2);
			}
		}

		private void AddWideRow(TableLayoutPanel table, string label, Control control)
		{
			int row = table.RowCount;
			table.RowCount = row + 1;
			table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			Label text = new Label();
			text.Text = label;
			text.AutoSize = true;
			text.Anchor = AnchorStyles.Left;
			text.Margin = new Padding(3, 7, 6, 3);
			table.Controls.Add(text, 0, row);
			control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
			control.Margin = new Padding(3, 3, 9, 3);
			table.Controls.Add(control, 1, row);
			table.SetColumnSpan(control, 3);
		}

		private void AddCheckRow(TableLayoutPanel table, CheckBox first, CheckBox second)
		{
			int row = table.RowCount;
			table.RowCount = row + 1;
			table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			first.Anchor = AnchorStyles.Left;
			first.Margin = new Padding(3, 5, 9, 5);
			table.Controls.Add(first, 0, row);
			table.SetColumnSpan(first, 2);
			if (second != null)
			{
				second.Anchor = AnchorStyles.Left;
				second.Margin = new Padding(3, 5, 9, 5);
				table.Controls.Add(second, 2, row);
				table.SetColumnSpan(second, 2);
			}
		}

		private NumericUpDown NewInt(string key, decimal min, decimal max, decimal value, string tip)
		{
			NumericUpDown input = new NumericUpDown();
			input.Minimum = min;
			input.Maximum = max;
			input.Value = Clamp(value, min, max);
			input.Width = 128;
			input.TextAlign = HorizontalAlignment.Right;
			input.ThousandsSeparator = true;
			input.ValueChanged += FieldChanged;
			mIntFields[key] = input;
			mDefaults[key] = "i:" + ((int)value).ToString(CultureInfo.InvariantCulture);
			mTips.SetToolTip(input, key + " — " + tip);
			return input;
		}

		private NumericUpDown NewFloat(string key, decimal min, decimal max, float value, string tip)
		{
			NumericUpDown input = new NumericUpDown();
			input.Minimum = min;
			input.Maximum = max;
			input.Value = Clamp((decimal)value, min, max);
			input.DecimalPlaces = 3;
			input.Increment = 1m;
			input.Width = 128;
			input.TextAlign = HorizontalAlignment.Right;
			input.ValueChanged += FieldChanged;
			mFloatFields[key] = input;
			mDefaults[key] = "f:" + value.ToString("R", CultureInfo.InvariantCulture);
			mTips.SetToolTip(input, key + " — " + tip);
			return input;
		}

		private CheckBox NewBool(string key, string label, bool value, string tip)
		{
			CheckBox box = new CheckBox();
			box.Text = label;
			box.AutoSize = true;
			box.Checked = value;
			box.CheckedChanged += FieldChanged;
			mBoolFields[key] = box;
			mDefaults[key] = "i:" + (value ? "1" : "0");
			mTips.SetToolTip(box, key + " — " + tip);
			return box;
		}

		private TextBox NewText(string key, string value, string tip)
		{
			TextBox box = new TextBox();
			box.Text = value;
			box.Width = 320;
			box.TextChanged += FieldChanged;
			mTextFields[key] = box;
			mDefaults[key] = "s:" + Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
			mTips.SetToolTip(box, key + " — " + tip);
			return box;
		}

		private ComboBox NewCombo(string key, string[] items, int value, string tip)
		{
			ComboBox box = new ComboBox();
			box.DropDownStyle = ComboBoxStyle.DropDownList;
			box.Items.AddRange(items);
			box.Width = 180;
			box.SelectedIndex = value >= 0 && value < items.Length ? value : 0;
			box.SelectedIndexChanged += FieldChanged;
			mComboFields[key] = box;
			mDefaults[key] = "i:" + (value >= 0 && value < items.Length ? value : 0).ToString(CultureInfo.InvariantCulture);
			mTips.SetToolTip(box, key + " — " + tip);
			return box;
		}

		private static decimal Clamp(decimal value, decimal min, decimal max)
		{
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		private void BuildTabs()
		{
			BuildPlayerTab();
			BuildWeaponsTab();
			BuildScoresTab();
			BuildAchievementsTab();
			BuildSettingsTab();
			BuildRawTab();
		}

		private void BuildPlayerTab()
		{
			TabPage page = NewTab("Player");
			TableLayoutPanel root = NewPageTable(page);

			GroupBox attributes = NewGroup("Attributes  (0–10, earned with XP)");
			TableLayoutPanel t = NewFieldTable(attributes);
			mStrength = NewInt("PSL", 0, 10, 0, "Strength level. 10 unlocks the Man of Steel achievement.");
			mStamina = NewInt("PSTL", 0, 10, 0, "Stamina level. Each level adds 20 to maximum energy.");
			mFirepower = NewInt("PFL", 0, 10, 0, "Firepower level.");
			mSpeed = NewInt("PSPL", 0, 10, 0, "Speed level.");
			mUnspent = NewInt("PXPPA", 0, 9999, 0, "XP points waiting to be spent in the store.");
			AddPairRow(t, "Strength", mStrength, "Stamina", mStamina);
			AddPairRow(t, "Firepower", mFirepower, "Speed", mSpeed);
			AddPairRow(t, "Unspent XP points", mUnspent, null, null);
			mDerived = new Label();
			mDerived.AutoSize = true;
			mDerived.ForeColor = Color.FromArgb(80, 80, 80);
			AddWideRow(t, "Derived", mDerived);
			AddGroup(root, attributes);

			GroupBox resources = NewGroup("Resources");
			t = NewFieldTable(resources);
			NumericUpDown coins = NewInt("PC", 0, 2000000000m, 0, "Coins in the wallet.");
			NumericUpDown xp = NewFloat("PXP", 0, 10000000m, 0f, "Experience collected towards the next XP point.");
			NumericUpDown energy = NewFloat("PE", 0, 1000000m, 100f, "Current energy. Maximum is 100 + Stamina × 20.");
			NumericUpDown variable = NewFloat("PVE", 0, 1000000m, 100f, "Current variable energy used by some weapons.");
			AddPairRow(t, "Coins", coins, "Experience (XP)", xp);
			AddPairRow(t, "Energy", energy, "Variable energy", variable);
			AddGroup(root, resources);

			GroupBox progress = NewGroup("Campaign progress");
			t = NewFieldTable(progress);
			NumericUpDown mlu = NewInt("MLU", 0, 10, 0, "Highest level that may be selected: 0 = only Suburbia, 9 = Castle, 10 = every level cleared.");
			NumericUpDown llp = NewInt("LLP", 0, 9, 0, "Last campaign level played (0–9).");
			NumericUpDown lslp = NewInt("LSLP", 0, 99, 0, "Last sub-level played inside the current level.");
			NumericUpDown lchp = NewInt("LCHP", 0, 999, 0, "Last checkpoint reached in the current level.");
			NumericUpDown score = NewInt("SCO", 0, 2147483647m, 0, "Score of the current campaign run.");
			TextBox level = NewText("LTL", "MainMenu", "Scene the game loads when the campaign resumes.");
			CheckBox startInMap = NewBool("SMMM", "Start the main menu in the campaign map", false, "When ticked, the main menu opens on the campaign map instead of the title screen.");
			AddPairRow(t, "Max level unlocked", mlu, "Last level played", llp);
			AddPairRow(t, "Last sub-level", lslp, "Last checkpoint", lchp);
			AddPairRow(t, "Current run score", score, null, null);
			AddWideRow(t, "Level to load", level);
			AddCheckRow(t, startInMap, null);
			AddGroup(root, progress);

			GroupBox perks = NewGroup("Permanent upgrades  (0–10)");
			t = NewFieldTable(perks);
			NumericUpDown wings = NewInt("F11FWL", 0, 10, 0, "Fat Wings: extra mid-air swings.");
			NumericUpDown multiplier = NewInt("F11CML", 0, 10, 0, "Coin Multiplier: more coins from pickups.");
			NumericUpDown feet = NewInt("F11BFL", 0, 10, 0, "Bunny Feet: cheaper jumps and air strikes.");
			AddPairRow(t, "Fat Wings", wings, "Coin Multiplier", multiplier);
			AddPairRow(t, "Bunny Feet", feet, null, null);
			AddGroup(root, perks);

			UpdateDerived();
		}

		private void BuildWeaponsTab()
		{
			TabPage page = NewTab("Weapons");
			TableLayoutPanel root = NewPageTable(page);

			Label note = new Label();
			note.AutoSize = true;
			note.MaximumSize = new Size(980, 0);
			note.ForeColor = Color.FromArgb(80, 80, 80);
			note.Text = "The game saves owned weapons as a numbered list; the slot number is not the weapon id. Levels run 1–5 and ammo is stored per slot. Equipped weapons are a second list used by the in-game selector.";
			root.RowCount = 1;
			root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			root.Controls.Add(note, 0, 0);

			mOwnedGrid = NewInventoryGroup("Owned weapons", false);
			AddGroup(root, mOwnedGrid.Box);
			mEquippedGrid = NewInventoryGroup("Equipped weapons", true);
			AddGroup(root, mEquippedGrid.Box);

			GroupBox current = NewGroup("Weapon in hand");
			TableLayoutPanel t = NewFieldTable(current);
			string[] all = new string[WeaponLabels.Length];
			Array.Copy(WeaponLabels, all, WeaponLabels.Length);
			mWeaponCombo = NewCombo("WBU", all, 7, "Weapon selected when a level starts. Nada (17) means unarmed.");
			AddPairRow(t, "Weapon", mWeaponCombo, null, null);
			AddGroup(root, current);
		}

		private GridUi NewInventoryGroup(string title, bool equipped)
		{
			GridUi ui = new GridUi();
			ui.Equipped = equipped;
			ui.Box = NewGroup(title);

			Panel panel = new Panel();
			panel.Dock = DockStyle.Top;
			panel.Height = equipped ? 210 : 240;
			panel.Margin = new Padding(0);

			DataGridView grid = new DataGridView();
			grid.Dock = DockStyle.Fill;
			grid.BackgroundColor = Color.White;
			grid.BorderStyle = BorderStyle.FixedSingle;
			grid.AllowUserToAddRows = false;
			grid.AllowUserToDeleteRows = false;
			grid.AllowUserToResizeRows = false;
			grid.RowHeadersVisible = false;
			grid.MultiSelect = false;
			grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grid.EditMode = DataGridViewEditMode.EditOnEnter;
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

			DataGridViewTextBoxColumn slot = new DataGridViewTextBoxColumn();
			slot.HeaderText = "#";
			slot.Width = 38;
			slot.ReadOnly = true;
			slot.SortMode = DataGridViewColumnSortMode.NotSortable;
			grid.Columns.Add(slot);

			DataGridViewComboBoxColumn weapon = new DataGridViewComboBoxColumn();
			weapon.HeaderText = "Weapon";
			weapon.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			weapon.FillWeight = 62f;
			weapon.FlatStyle = FlatStyle.Flat;
			weapon.Items.AddRange(WeaponLabels[0], WeaponLabels[1], WeaponLabels[2], WeaponLabels[3], WeaponLabels[4],
				WeaponLabels[5], WeaponLabels[6], WeaponLabels[7], WeaponLabels[8], WeaponLabels[9], WeaponLabels[10],
				WeaponLabels[11], WeaponLabels[12], WeaponLabels[13], WeaponLabels[14], WeaponLabels[15], WeaponLabels[16]);
			grid.Columns.Add(weapon);

			if (!equipped)
			{
				DataGridViewComboBoxColumn level = new DataGridViewComboBoxColumn();
				level.HeaderText = "Level";
				level.Width = 64;
				level.FlatStyle = FlatStyle.Flat;
				level.Items.AddRange("1", "2", "3", "4", "5");
				grid.Columns.Add(level);

				DataGridViewTextBoxColumn ammo = new DataGridViewTextBoxColumn();
				ammo.HeaderText = "Ammo";
				ammo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				ammo.FillWeight = 24f;
				grid.Columns.Add(ammo);
			}

			FlowLayoutPanel bar = new FlowLayoutPanel();
			bar.Dock = DockStyle.Bottom;
			bar.Height = 36;
			bar.FlowDirection = FlowDirection.LeftToRight;
			bar.WrapContents = false;
			bar.Padding = new Padding(0, 5, 0, 0);

			Button add = new Button();
			add.Text = "Add slot";
			add.Width = 92;
			add.Height = 26;
			Button remove = new Button();
			remove.Text = "Remove slot";
			remove.Width = 108;
			remove.Height = 26;
			remove.Enabled = false;
			bar.Controls.Add(add);
			bar.Controls.Add(remove);

			panel.Controls.Add(grid);
			panel.Controls.Add(bar);
			ui.Box.Controls.Add(panel);
			ui.Grid = grid;
			ui.Add = add;
			ui.Remove = remove;

			add.Click += delegate
			{
				if (ui.Equipped)
				{
					AddEquippedRow(ui);
				}
				else
				{
					AddOwnedRow(ui);
				}
			};
			remove.Click += delegate
			{
				if (grid.CurrentRow != null)
				{
					grid.Rows.Remove(grid.CurrentRow);
					Renumber(grid);
					MarkDirty();
				}
			};
			grid.SelectionChanged += delegate { remove.Enabled = grid.CurrentRow != null; };
			grid.CellValueChanged += delegate { MarkDirty(); };
			return ui;
		}

		private void BuildScoresTab()
		{
			TabPage page = NewTab("Scores");
			TableLayoutPanel root = NewPageTable(page);

			GroupBox campaign = NewGroup("Campaign high scores");
			TableLayoutPanel t = NewFieldTable(campaign);
			for (int i = 0; i < 10; i += 2)
			{
				NumericUpDown left = NewInt("CHS" + i, 0, 2147483647m, 0, "Best campaign score for " + LevelNames[i] + ".");
				NumericUpDown right = NewInt("CHS" + (i + 1), 0, 2147483647m, 0, "Best campaign score for " + LevelNames[i + 1] + ".");
				AddPairRow(t, LevelNames[i], left, LevelNames[i + 1], right);
			}
			AddGroup(root, campaign);

			GroupBox survival = NewGroup("Survival high scores");
			t = NewFieldTable(survival);
			for (int i = 0; i < 10; i += 2)
			{
				NumericUpDown left = NewInt("SHS" + i, 0, 2147483647m, 0, "Best survival score for " + LevelNames[i] + ".");
				NumericUpDown right = NewInt("SHS" + (i + 1), 0, 2147483647m, 0, "Best survival score for " + LevelNames[i + 1] + ".");
				AddPairRow(t, LevelNames[i], left, LevelNames[i + 1], right);
			}
			AddGroup(root, survival);

			GroupBox totals = NewGroup("Lifetime totals");
			t = NewFieldTable(totals);
			NumericUpDown points = NewInt("TPOI", 0, 2147483647m, 0, "Lifetime points reported to the leaderboard.");
			NumericUpDown kills = NewInt("TKIL", 0, 2147483647m, 0, "Lifetime vampire kills.");
			NumericUpDown katana = NewInt("TKILKAT", 0, 2147483647m, 0, "Kills made with the katana.");
			NumericUpDown bat = NewInt("TKILBAT", 0, 2147483647m, 0, "Kills made with the bat.");
			NumericUpDown flame = NewInt("TKILFLA", 0, 2147483647m, 0, "Kills made with the flamethrower.");
			AddPairRow(t, "Lifetime points", points, "Total kills", kills);
			AddPairRow(t, "Katana kills", katana, "Bat kills", bat);
			AddPairRow(t, "Flamethrower kills", flame, null, null);
			AddGroup(root, totals);
		}

		private void BuildAchievementsTab()
		{
			TabPage page = NewTab("Achievements");
			TableLayoutPanel root = NewPageTable(page);

			GroupBox group = NewGroup("Achievements");
			TableLayoutPanel t = new TableLayoutPanel();
			t.Dock = DockStyle.Top;
			t.AutoSize = true;
			t.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			t.ColumnCount = 2;
			t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			group.Controls.Add(t);

			for (int i = 0; i < AchievementKeys.Length; i += 2)
			{
				CheckBox first = NewBool(AchievementKeys[i], AchievementLabels[i], false, "Achievement flag.");
				mAchievementBoxes.Add(first);
				CheckBox second = null;
				if (i + 1 < AchievementKeys.Length)
				{
					second = NewBool(AchievementKeys[i + 1], AchievementLabels[i + 1], false, "Achievement flag.");
					mAchievementBoxes.Add(second);
				}
				AddCheckRowSimple(t, first, second);
			}

			FlowLayoutPanel bar = new FlowLayoutPanel();
			bar.Dock = DockStyle.Bottom;
			bar.AutoSize = true;
			bar.WrapContents = false;
			bar.Margin = new Padding(0, 6, 0, 0);
			Button all = new Button();
			all.Text = "Unlock all";
			all.Width = 92;
			Button none = new Button();
			none.Text = "Clear all";
			none.Width = 92;
			bar.Controls.Add(all);
			bar.Controls.Add(none);
			all.Click += delegate
			{
				for (int i = 0; i < mAchievementBoxes.Count; i++)
				{
					mAchievementBoxes[i].Checked = true;
				}
				MarkDirty();
			};
			none.Click += delegate
			{
				for (int i = 0; i < mAchievementBoxes.Count; i++)
				{
					mAchievementBoxes[i].Checked = false;
				}
				MarkDirty();
			};

			Panel holder = new Panel();
			holder.Dock = DockStyle.Top;
			holder.AutoSize = true;
			holder.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			holder.Controls.Add(bar);
			holder.Controls.Add(t);
			group.Controls.Add(holder);
			AddGroup(root, group);
		}

		private void AddCheckRowSimple(TableLayoutPanel table, CheckBox first, CheckBox second)
		{
			int row = table.RowCount;
			table.RowCount = row + 1;
			table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			first.Anchor = AnchorStyles.Left;
			first.Margin = new Padding(6, 5, 9, 5);
			table.Controls.Add(first, 0, row);
			if (second != null)
			{
				second.Anchor = AnchorStyles.Left;
				second.Margin = new Padding(6, 5, 9, 5);
				table.Controls.Add(second, 1, row);
			}
		}

		private void BuildSettingsTab()
		{
			TabPage page = NewTab("Settings");
			TableLayoutPanel root = NewPageTable(page);

			GroupBox audio = NewGroup("Audio");
			TableLayoutPanel t = NewFieldTable(audio);
			CheckBox sound = NewBool("SO", "Sound effects on", true, "Sound effect volume switch.");
			CheckBox music = NewBool("MO", "Music on", true, "Music volume switch.");
			AddCheckRow(t, sound, music);
			AddGroup(root, audio);

			GroupBox gameplay = NewGroup("Gameplay");
			t = NewFieldTable(gameplay);
			ComboBox difficulty = NewCombo("F11DL", new string[] { "Easy", "Normal", "Hard", "Insane" }, 1, "Difficulty selected for the campaign.");
			CheckBox autoWeapon = NewBool("SETAW", "Auto weapon switch", true, "Switch weapons automatically when ammo runs out.");
			CheckBox intro = NewBool("SETPI", "Play intro movie", true, "Play the intro when a campaign starts.");
			CheckBox tutorial = NewBool("PT", "Tutorial already played", false, "Stops the tutorial from starting again.");
			CheckBox dialog = NewBool("SWDB", "Warehouse dialog already shown", false, "Stops the warehouse hint from appearing again.");
			AddPairRow(t, "Difficulty", difficulty, null, null);
			AddCheckRow(t, autoWeapon, intro);
			AddCheckRow(t, tutorial, dialog);
			AddGroup(root, gameplay);

			GroupBox data = NewGroup("Data");
			t = NewFieldTable(data);
			CheckBox cloud = NewBool("SETCS", "Cloud sync enabled", true, "Uploads the profile to the cloud when the game saves.");
			CheckBox registered = NewBool("RAGW", "Registered at GameWhizzes", false, "Legacy registration flag.");
			AddCheckRow(t, cloud, registered);
			mVersionBox = new TextBox();
			mVersionBox.ReadOnly = true;
			mVersionBox.Width = 160;
			mVersionBox.BackColor = Color.WhiteSmoke;
			AddPairRow(t, "Profile version", mVersionBox, null, null);
			AddGroup(root, data);

			Label note = new Label();
			note.AutoSize = true;
			note.MaximumSize = new Size(980, 0);
			note.ForeColor = Color.FromArgb(80, 80, 80);
			note.Text = "Video settings (resolution, vsync, frame cap, touch controls) live in the game's own preferences, not in FangzHD.save, so they are not editable here.";
			root.RowCount = root.RowCount + 1;
			root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			root.Controls.Add(note, 0, root.RowCount - 1);
		}

		private void BuildRawTab()
		{
			TabPage page = NewTab("Raw data");
			page.Padding = new Padding(8);

			TableLayoutPanel layout = new TableLayoutPanel();
			layout.Dock = DockStyle.Fill;
			layout.ColumnCount = 1;
			layout.RowCount = 2;
			layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			page.Controls.Add(layout);

			FlowLayoutPanel bar = new FlowLayoutPanel();
			bar.AutoSize = true;
			bar.WrapContents = false;
			bar.Dock = DockStyle.Top;
			bar.Padding = new Padding(0, 0, 0, 6);

			mRawShowTech = new CheckBox();
			mRawShowTech.Text = "Show checksum and index lines";
			mRawShowTech.AutoSize = true;
			mRawShowTech.CheckedChanged += delegate { RebuildRawGrid(); };
			mRawFilter = new TextBox();
			mRawFilter.Width = 200;
			mRawFilter.TextChanged += delegate { RebuildRawGrid(); };
			Label filterLabel = new Label();
			filterLabel.Text = "Filter:";
			filterLabel.AutoSize = true;
			filterLabel.Margin = new Padding(12, 6, 3, 0);
			Button repair = new Button();
			repair.Text = "Repair checksums";
			repair.Width = 150;
			repair.Click += delegate { RepairChecksums(); };

			bar.Controls.Add(mRawShowTech);
			bar.Controls.Add(filterLabel);
			bar.Controls.Add(mRawFilter);
			bar.Controls.Add(repair);
			layout.Controls.Add(bar, 0, 0);

			mRawGrid = new DataGridView();
			mRawGrid.Dock = DockStyle.Fill;
			mRawGrid.BackgroundColor = Color.White;
			mRawGrid.BorderStyle = BorderStyle.FixedSingle;
			mRawGrid.AllowUserToAddRows = false;
			mRawGrid.AllowUserToDeleteRows = false;
			mRawGrid.AllowUserToResizeRows = false;
			mRawGrid.RowHeadersVisible = false;
			mRawGrid.ReadOnly = true;
			mRawGrid.MultiSelect = false;
			mRawGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

			DataGridViewTextBoxColumn key = new DataGridViewTextBoxColumn();
			key.HeaderText = "Key";
			key.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			key.FillWeight = 30f;
			DataGridViewTextBoxColumn type = new DataGridViewTextBoxColumn();
			type.HeaderText = "Type";
			type.Width = 64;
			DataGridViewTextBoxColumn value = new DataGridViewTextBoxColumn();
			value.HeaderText = "Value";
			value.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			value.FillWeight = 55f;
			DataGridViewTextBoxColumn state = new DataGridViewTextBoxColumn();
			state.HeaderText = "Checksum";
			state.Width = 150;
			mRawGrid.Columns.Add(key);
			mRawGrid.Columns.Add(type);
			mRawGrid.Columns.Add(value);
			mRawGrid.Columns.Add(state);
			layout.Controls.Add(mRawGrid, 0, 1);
		}

		private void FieldChanged(object sender, EventArgs e)
		{
			UpdateDerived();
			MarkDirty();
		}

		private void UpdateDerived()
		{
			if (mDerived == null)
			{
				return;
			}
			int level = (int)mUnspent.Value + (int)mStrength.Value + (int)mStamina.Value + (int)mFirepower.Value + (int)mSpeed.Value;
			int maxEnergy = 100 + (int)mStamina.Value * 20;
			mDerived.Text = "Player level " + level + " · maximum energy " + maxEnergy + " · unspent points count towards the level.";
		}

		private void MarkDirty()
		{
			if (mLoading)
			{
				return;
			}
			if (!mDirty)
			{
				mDirty = true;
				UpdateDirty();
			}
		}

		private void UpdateDirty()
		{
			if (mStatusDirty == null)
			{
				return;
			}
			if (mProfile == null)
			{
				mStatusDirty.Text = "No profile loaded";
				mStatusDirty.ForeColor = SystemColors.ControlText;
			}
			else if (mDirty)
			{
				mStatusDirty.Text = "Unsaved changes";
				mStatusDirty.ForeColor = Color.Firebrick;
			}
			else
			{
				mStatusDirty.Text = "Saved";
				mStatusDirty.ForeColor = Color.ForestGreen;
			}
			string title = mPath == null ? AppTitle : AppTitle + " — " + Path.GetFileName(mPath);
			Text = mDirty ? title + " *" : title;
		}

		private string CurrentRaw(string key)
		{
			NumericUpDown intField;
			if (mIntFields.TryGetValue(key, out intField))
			{
				return "i:" + ((int)intField.Value).ToString(CultureInfo.InvariantCulture);
			}
			NumericUpDown floatField;
			if (mFloatFields.TryGetValue(key, out floatField))
			{
				float value = (float)floatField.Value;
				return "f:" + value.ToString("R", CultureInfo.InvariantCulture);
			}
			CheckBox boolField;
			if (mBoolFields.TryGetValue(key, out boolField))
			{
				return "i:" + (boolField.Checked ? "1" : "0");
			}
			TextBox textField;
			if (mTextFields.TryGetValue(key, out textField))
			{
				return "s:" + Convert.ToBase64String(Encoding.UTF8.GetBytes(textField.Text));
			}
			ComboBox comboField;
			if (mComboFields.TryGetValue(key, out comboField))
			{
				return "i:" + Math.Max(0, comboField.SelectedIndex).ToString(CultureInfo.InvariantCulture);
			}
			return null;
		}

		private static bool TryReadDefault(string raw, out SaveValueType type, out string data)
		{
			return SaveFile.TryParseRaw(raw, out type, out data);
		}

		private void FillFields()
		{
			foreach (KeyValuePair<string, NumericUpDown> pair in mIntFields)
			{
				string key = pair.Key;
				NumericUpDown input = pair.Value;
				int value;
				if (mProfile.TryGetInt(key, out value))
				{
					input.Value = Clamp((decimal)value, input.Minimum, input.Maximum);
				}
				else
				{
					SaveValueType type;
					string data;
					TryReadDefault(mDefaults[key], out type, out data);
					int fallback;
					int.TryParse(data, NumberStyles.Integer, CultureInfo.InvariantCulture, out fallback);
					input.Value = Clamp((decimal)fallback, input.Minimum, input.Maximum);
				}
			}
			foreach (KeyValuePair<string, NumericUpDown> pair in mFloatFields)
			{
				string key = pair.Key;
				NumericUpDown input = pair.Value;
				float value;
				if (mProfile.TryGetFloat(key, out value))
				{
					input.Value = Clamp((decimal)value, input.Minimum, input.Maximum);
				}
				else
				{
					SaveValueType type;
					string data;
					TryReadDefault(mDefaults[key], out type, out data);
					float fallback;
					float.TryParse(data, NumberStyles.Float, CultureInfo.InvariantCulture, out fallback);
					input.Value = Clamp((decimal)fallback, input.Minimum, input.Maximum);
				}
			}
			foreach (KeyValuePair<string, CheckBox> pair in mBoolFields)
			{
				int value;
				if (mProfile.TryGetInt(pair.Key, out value))
				{
					pair.Value.Checked = value != 0;
				}
				else
				{
					pair.Value.Checked = mDefaults[pair.Key] == "i:1";
				}
			}
			foreach (KeyValuePair<string, TextBox> pair in mTextFields)
			{
				string value;
				if (mProfile.TryGetString(pair.Key, out value))
				{
					pair.Value.Text = value;
				}
				else
				{
					SaveValueType type;
					string data;
					if (TryReadDefault(mDefaults[pair.Key], out type, out data))
					{
						try
						{
							pair.Value.Text = Encoding.UTF8.GetString(Convert.FromBase64String(data));
						}
						catch (FormatException)
						{
							pair.Value.Text = string.Empty;
						}
					}
				}
			}
			foreach (KeyValuePair<string, ComboBox> pair in mComboFields)
			{
				int value;
				if (mProfile.TryGetInt(pair.Key, out value) && value >= 0 && value < pair.Value.Items.Count)
				{
					pair.Value.SelectedIndex = value;
				}
				else
				{
					SaveValueType type;
					string data;
					TryReadDefault(mDefaults[pair.Key], out type, out data);
					int fallback;
					int.TryParse(data, NumberStyles.Integer, CultureInfo.InvariantCulture, out fallback);
					pair.Value.SelectedIndex = fallback >= 0 && fallback < pair.Value.Items.Count ? fallback : 0;
				}
			}
			mVersionBox.Text = mProfile.GetString("Version", string.Empty);
			UpdateDerived();
		}

		private void ApplyFields()
		{
			foreach (string key in mIntFields.Keys)
			{
				ApplyRawIfChanged(key);
			}
			foreach (string key in mFloatFields.Keys)
			{
				ApplyRawIfChanged(key);
			}
			foreach (string key in mBoolFields.Keys)
			{
				ApplyRawIfChanged(key);
			}
			foreach (string key in mTextFields.Keys)
			{
				ApplyRawIfChanged(key);
			}
			foreach (string key in mComboFields.Keys)
			{
				ApplyRawIfChanged(key);
			}
		}

		private void ApplyRawIfChanged(string key)
		{
			string raw = CurrentRaw(key);
			string baseline;
			if (raw == null)
			{
				return;
			}
			if (mBaseline.TryGetValue(key, out baseline) && baseline == raw)
			{
				return;
			}
			mProfile.SetRaw(key, raw);
		}

		private void FillGrids()
		{
			mOwnedGrid.Grid.Rows.Clear();
			mEquippedGrid.Grid.Rows.Clear();
			mLoadedOwned = new List<OwnedSlot>();
			mLoadedEquipped = new List<int>();
			mMaxOwnedIndex = -1;
			mMaxEquippedIndex = -1;

			int count = mProfile.GetInt("POW", 0);
			if (count < 0)
			{
				count = 0;
			}
			if (count > WeaponLabels.Length - 1)
			{
				count = WeaponLabels.Length - 1;
			}
			for (int i = 0; i < count; i++)
			{
				OwnedSlot slot = new OwnedSlot();
				slot.Weapon = Math.Max(0, Math.Min(WeaponLabels.Length - 2, mProfile.GetInt("POW" + i, 0)));
				slot.Level = Math.Max(1, Math.Min(5, mProfile.GetInt("POWL" + i, 1)));
				slot.Ammo = Math.Max(0, mProfile.GetInt("POWCA" + i, 0));
				mLoadedOwned.Add(slot);
				mOwnedGrid.Grid.Rows.Add((i + 1).ToString(CultureInfo.InvariantCulture), WeaponLabels[slot.Weapon], slot.Level.ToString(CultureInfo.InvariantCulture), slot.Ammo.ToString(CultureInfo.InvariantCulture));
			}

			int equipped = mProfile.GetInt("NEW", 0);
			if (equipped < 0)
			{
				equipped = 0;
			}
			if (equipped > WeaponLabels.Length - 1)
			{
				equipped = WeaponLabels.Length - 1;
			}
			for (int i = 0; i < equipped; i++)
			{
				int id = Math.Max(0, Math.Min(WeaponLabels.Length - 2, mProfile.GetInt("NEW" + i, 0)));
				mLoadedEquipped.Add(id);
				mEquippedGrid.Grid.Rows.Add((i + 1).ToString(CultureInfo.InvariantCulture), WeaponLabels[id]);
			}

			for (int i = 0; i < mProfile.Entries.Count; i++)
			{
				string key = mProfile.Entries[i].Key;
				mMaxOwnedIndex = Math.Max(mMaxOwnedIndex, IndexOfKey(key, "POW"));
				mMaxOwnedIndex = Math.Max(mMaxOwnedIndex, IndexOfKey(key, "POWL"));
				mMaxOwnedIndex = Math.Max(mMaxOwnedIndex, IndexOfKey(key, "POWCA"));
				mMaxEquippedIndex = Math.Max(mMaxEquippedIndex, IndexOfKey(key, "NEW"));
			}
			Renumber(mOwnedGrid.Grid);
			Renumber(mEquippedGrid.Grid);
		}

		private static int IndexOfKey(string key, string prefix)
		{
			if (!key.StartsWith(prefix, StringComparison.Ordinal) || key.Length == prefix.Length)
			{
				return -1;
			}
			string suffix = key.Substring(prefix.Length);
			if (suffix == "_checksum" || suffix == "_used_key")
			{
				return -1;
			}
			int index;
			return int.TryParse(suffix, NumberStyles.Integer, CultureInfo.InvariantCulture, out index) ? index : -1;
		}

		private static void Renumber(DataGridView grid)
		{
			for (int i = 0; i < grid.Rows.Count; i++)
			{
				grid.Rows[i].Cells[0].Value = (i + 1).ToString(CultureInfo.InvariantCulture);
			}
		}

		private void AddOwnedRow(GridUi ui)
		{
			bool[] used = new bool[WeaponLabels.Length - 1];
			for (int i = 0; i < ui.Grid.Rows.Count; i++)
			{
				int id;
				string text = Convert.ToString(ui.Grid.Rows[i].Cells[1].Value, CultureInfo.InvariantCulture);
				if (TryWeaponId(text, out id) && id >= 0 && id < used.Length)
				{
					used[id] = true;
				}
			}
			int pick = -1;
			for (int i = 0; i < used.Length; i++)
			{
				if (!used[i])
				{
					pick = i;
					break;
				}
			}
			if (pick < 0)
			{
				MessageBox.Show(this, "All weapons are already in the owned list.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			ui.Grid.Rows.Add(string.Empty, WeaponLabels[pick], "1", "0");
			Renumber(ui.Grid);
			MarkDirty();
		}

		private void AddEquippedRow(GridUi ui)
		{
			if (ui.Grid.Rows.Count >= EquippedWeaponSlotLimit)
			{
				MessageBox.Show(this, "The game has five equipped-weapon slots. Remove one before adding another.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			bool[] equipped = new bool[WeaponLabels.Length - 1];
			for (int i = 0; i < ui.Grid.Rows.Count; i++)
			{
				int id;
				string text = Convert.ToString(ui.Grid.Rows[i].Cells[1].Value, CultureInfo.InvariantCulture);
				if (TryWeaponId(text, out id) && id >= 0 && id < equipped.Length)
				{
					equipped[id] = true;
				}
			}
			int pick = -1;
			for (int i = 0; i < mOwnedGrid.Grid.Rows.Count; i++)
			{
				int id;
				string text = Convert.ToString(mOwnedGrid.Grid.Rows[i].Cells[1].Value, CultureInfo.InvariantCulture);
				if (TryWeaponId(text, out id) && id >= 0 && id < equipped.Length && !equipped[id])
				{
					pick = id;
					break;
				}
			}
			if (pick < 0)
			{
				MessageBox.Show(this, "Every owned weapon is already equipped. Add an owned weapon first.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			ui.Grid.Rows.Add(string.Empty, WeaponLabels[pick]);
			Renumber(ui.Grid);
			MarkDirty();
		}

		private static bool TryWeaponId(string label, out int id)
		{
			for (int i = 0; i < WeaponLabels.Length; i++)
			{
				if (string.Equals(WeaponLabels[i], label, StringComparison.Ordinal))
				{
					id = i;
					return true;
				}
			}
			id = -1;
			return false;
		}

		private List<OwnedSlot> ReadOwnedGrid()
		{
			List<OwnedSlot> list = new List<OwnedSlot>();
			HashSet<int> seen = new HashSet<int>();
			for (int i = 0; i < mOwnedGrid.Grid.Rows.Count; i++)
			{
				DataGridViewRow row = mOwnedGrid.Grid.Rows[i];
				string weaponText = Convert.ToString(row.Cells[1].Value, CultureInfo.InvariantCulture);
				int weapon;
				if (!TryWeaponId(weaponText, out weapon) || weapon < 0 || weapon > WeaponLabels.Length - 2)
				{
					throw new SaveFormatException("Owned weapon slot " + (i + 1) + " has no valid weapon selected.");
				}
				if (!seen.Add(weapon))
				{
					throw new SaveFormatException("Owned weapon slot " + (i + 1) + " repeats " + WeaponLabels[weapon] + ". The game keeps one entry per weapon; remove the duplicate.");
				}
				int level;
				if (!int.TryParse(Convert.ToString(row.Cells[2].Value, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out level) || level < 1 || level > 5)
				{
					throw new SaveFormatException("Owned weapon slot " + (i + 1) + " has a level outside 1–5.");
				}
				int ammo;
				if (!int.TryParse(Convert.ToString(row.Cells[3].Value, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out ammo) || ammo < 0)
				{
					throw new SaveFormatException("Owned weapon slot " + (i + 1) + " has invalid ammo. Use a whole number of 0 or more.");
				}
				OwnedSlot slot = new OwnedSlot();
				slot.Weapon = weapon;
				slot.Level = level;
				slot.Ammo = ammo;
				list.Add(slot);
			}
			return list;
		}

		private List<int> ReadEquippedGrid()
		{
			// An over-full profile still opens so the extra rows can be deleted,
			// but it cannot be written back with more slots than the game has.
			if (mEquippedGrid.Grid.Rows.Count > EquippedWeaponSlotLimit)
			{
				throw new SaveFormatException("The game has five equipped-weapon slots, but this profile lists " +
					mEquippedGrid.Grid.Rows.Count.ToString(CultureInfo.InvariantCulture) +
					" equipped weapons. Remove the extra equipped-weapon row" +
					(mEquippedGrid.Grid.Rows.Count - EquippedWeaponSlotLimit == 1 ? "" : "s") +
					" before saving.");
			}
			List<int> list = new List<int>();
			HashSet<int> seen = new HashSet<int>();
			for (int i = 0; i < mEquippedGrid.Grid.Rows.Count; i++)
			{
				int weapon;
				if (!TryWeaponId(Convert.ToString(mEquippedGrid.Grid.Rows[i].Cells[1].Value, CultureInfo.InvariantCulture), out weapon) || weapon < 0 || weapon > WeaponLabels.Length - 2)
				{
					throw new SaveFormatException("Equipped weapon slot " + (i + 1) + " has no valid weapon selected.");
				}
				if (!seen.Add(weapon))
				{
					throw new SaveFormatException("Equipped weapon slot " + (i + 1) + " repeats " + WeaponLabels[weapon] + ".");
				}
				list.Add(weapon);
			}
			return list;
		}

		private static bool SameOwned(List<OwnedSlot> a, List<OwnedSlot> b)
		{
			if (a.Count != b.Count)
			{
				return false;
			}
			for (int i = 0; i < a.Count; i++)
			{
				if (a[i].Weapon != b[i].Weapon || a[i].Level != b[i].Level || a[i].Ammo != b[i].Ammo)
				{
					return false;
				}
			}
			return true;
		}

		private static bool SameEquipped(List<int> a, List<int> b)
		{
			if (a.Count != b.Count)
			{
				return false;
			}
			for (int i = 0; i < a.Count; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		private void ApplyOwned(List<OwnedSlot> owned)
		{
			for (int i = 0; i < owned.Count; i++)
			{
				mProfile.SetInt("POW" + i, owned[i].Weapon);
				mProfile.SetInt("POWL" + i, owned[i].Level);
				mProfile.SetInt("POWCA" + i, owned[i].Ammo);
			}
			mProfile.SetInt("POW", owned.Count);
			int last = Math.Max(mMaxOwnedIndex, mLoadedOwned.Count - 1);
			for (int i = owned.Count; i <= last; i++)
			{
				mProfile.DeleteKey("POW" + i);
				mProfile.DeleteKey("POWL" + i);
				mProfile.DeleteKey("POWCA" + i);
			}
		}

		private void ApplyEquipped(List<int> equipped)
		{
			for (int i = 0; i < equipped.Count; i++)
			{
				mProfile.SetInt("NEW" + i, equipped[i]);
			}
			mProfile.SetInt("NEW", equipped.Count);
			int last = Math.Max(mMaxEquippedIndex, mLoadedEquipped.Count - 1);
			for (int i = equipped.Count; i <= last; i++)
			{
				mProfile.DeleteKey("NEW" + i);
			}
		}

		private bool SaveProfile(bool saveAs)
		{
			if (mProfile == null)
			{
				return false;
			}

			// A cell can still be in edit mode when the Save button is pressed;
			// commit that text before the grids are read or it would be lost.
			try
			{
				if (mOwnedGrid != null)
				{
					mOwnedGrid.Grid.EndEdit();
				}
				if (mEquippedGrid != null)
				{
					mEquippedGrid.Grid.EndEdit();
				}
			}
			catch
			{
			}

			List<OwnedSlot> owned;
			List<int> equipped;
			try
			{
				owned = ReadOwnedGrid();
				equipped = ReadEquippedGrid();
			}
			catch (SaveFormatException e)
			{
				MessageBox.Show(this, e.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return false;
			}

			HashSet<int> ownedSet = new HashSet<int>();
			for (int i = 0; i < owned.Count; i++)
			{
				ownedSet.Add(owned[i].Weapon);
			}
			List<string> notOwned = new List<string>();
			for (int i = 0; i < equipped.Count; i++)
			{
				if (!ownedSet.Contains(equipped[i]))
				{
					notOwned.Add(WeaponLabels[equipped[i]]);
				}
			}
			int inHand = mWeaponCombo.SelectedIndex < 0 ? 7 : mWeaponCombo.SelectedIndex;
			if (inHand != WeaponLabels.Length - 1 && !ownedSet.Contains(inHand))
			{
				notOwned.Add(WeaponLabels[inHand] + " (in hand)");
			}
			if (notOwned.Count > 0)
			{
				string message = "These weapons are equipped or in hand but are not in the owned list:\n\n  " +
					string.Join(", ", notOwned.ToArray()) +
					"\n\nThe game expects equipped weapons to be owned. Save anyway?";
				if (MessageBox.Show(this, message, AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
				{
					return false;
				}
			}

			string target = mProfile.FilePath;
			if (saveAs)
			{
				SaveFileDialog dialog = new SaveFileDialog();
				dialog.Title = "Save profile as";
				dialog.Filter = "Fangz HD profile (FangzHD.save)|FangzHD.save|Profile files (*.save;*.bak)|*.save;*.bak|All files (*.*)|*.*";
				dialog.FileName = Path.GetFileName(mPath);
				dialog.InitialDirectory = Path.GetDirectoryName(mPath);
				dialog.OverwritePrompt = true;
				if (dialog.ShowDialog(this) != DialogResult.OK)
				{
					return false;
				}
				target = dialog.FileName;
			}

			if (File.Exists(target) && string.Equals(target, mProfile.FilePath, StringComparison.OrdinalIgnoreCase))
			{
				if (IsGameRunning())
				{
					if (MessageBox.Show(this,
						"Fangz HD is running. The game keeps its own copy of the profile and may overwrite this file when it saves or exits.\n\nClose the game first, then save.\n\nSave anyway?",
						AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
					{
						return false;
					}
				}
				FileInfo info = new FileInfo(target);
				if (info.LastWriteTimeUtc != mLoadedWriteTimeUtc || info.Length != mLoadedLength)
				{
					if (MessageBox.Show(this,
						"The profile file changed on disk since it was opened. The game may still be running.\n\nOverwrite it with the values in this window?",
						AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
					{
						return false;
					}
				}
			}

			ApplyFields();
			if (!SameOwned(owned, mLoadedOwned))
			{
				ApplyOwned(owned);
			}
			if (!SameEquipped(equipped, mLoadedEquipped))
			{
				ApplyEquipped(equipped);
			}

			if (!mProfile.IsDirty)
			{
				MessageBox.Show(this, "There are no changes to write.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
				mDirty = false;
				UpdateDirty();
				return true;
			}

			string backup = null;
			if (File.Exists(target))
			{
				try
				{
					backup = MakeBackup(target);
				}
				catch (Exception e)
				{
					if (MessageBox.Show(this,
						"A backup copy could not be created:\n\n" + e.Message + "\n\nSave without a backup?",
						AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
					{
						return false;
					}
				}
			}

			try
			{
				if (string.Equals(target, mProfile.FilePath, StringComparison.OrdinalIgnoreCase))
				{
					mProfile.Save();
				}
				else
				{
					mProfile.SaveTo(target);
				}
			}
			catch (Exception e)
			{
				MessageBox.Show(this,
					"The profile could not be written:\n\n" + e.Message +
					"\n\nIf Fangz HD is running, close it first and try again.",
					AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}

			string savedPath = mProfile.FilePath;
			ReloadProfile(savedPath, false);
			if (backup != null)
			{
				mHeaderStatus.Text = "Saved. Backup: " + Path.GetFileName(backup);
			}
			return true;
		}

		private static bool IsGameRunning()
		{
			try
			{
				return System.Diagnostics.Process.GetProcessesByName("FangzHD").Length > 0;
			}
			catch
			{
				return false;
			}
		}

		private static string MakeBackup(string path)
		{
			string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
			string backup = path + ".editor-" + stamp + ".bak";
			int attempt = 2;
			while (File.Exists(backup))
			{
				backup = path + ".editor-" + stamp + "-" + attempt.ToString(CultureInfo.InvariantCulture) + ".bak";
				attempt++;
			}
			File.Copy(path, backup, false);
			return backup;
		}

		private bool ReloadProfile(string path, bool confirmDiscard)
		{
			if (mDirty && confirmDiscard)
			{
				DialogResult answer = MessageBox.Show(this, "Discard the unsaved changes?", AppTitle, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
				if (answer != DialogResult.Yes)
				{
					return false;
				}
			}
			SaveFile loaded;
			try
			{
				loaded = SaveFile.Load(path);
				mLoadedWriteTimeUtc = File.GetLastWriteTimeUtc(loaded.FilePath);
				mLoadedLength = new FileInfo(loaded.FilePath).Length;
			}
			catch (Exception e)
			{
				MessageBox.Show(this, "The profile could not be opened:\n\n" + e.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}

			mProfile = loaded;
			mPath = loaded.FilePath;
			mLoading = true;
			try
			{
				FillFields();
				FillGrids();
				RebuildRawGrid();
			}
			finally
			{
				mLoading = false;
			}
			mBaseline.Clear();
			foreach (string key in mIntFields.Keys)
			{
				mBaseline[key] = CurrentRaw(key);
			}
			foreach (string key in mFloatFields.Keys)
			{
				mBaseline[key] = CurrentRaw(key);
			}
			foreach (string key in mBoolFields.Keys)
			{
				mBaseline[key] = CurrentRaw(key);
			}
			foreach (string key in mTextFields.Keys)
			{
				mBaseline[key] = CurrentRaw(key);
			}
			foreach (string key in mComboFields.Keys)
			{
				mBaseline[key] = CurrentRaw(key);
			}

			mDirty = false;
			mTabs.Enabled = true;
			mSaveButton.Enabled = true;
			mPathBox.Text = mPath;
			UpdateChecksumSummary();
			UpdateResetPanel();
			UpdateDirty();
			UpdateHeaderStatus();
			if (mProfile.Warnings.Count > 0)
			{
				mHeaderStatus.Text += " · " + mProfile.Warnings.Count + " format warning(s)";
			}

			// Load the active page's contents after the tab was enabled.
			if (mTabs.SelectedIndex < 0 && mTabs.TabPages.Count > 0)
			{
				mTabs.SelectedIndex = 0;
			}
			return true;
		}

		private void UpdateHeaderStatus()
		{
			if (mProfile == null)
			{
				mHeaderStatus.Text = "Open FangzHD.save to begin.";
				return;
			}
			string text = mProfile.Entries.Count.ToString(CultureInfo.InvariantCulture) + " lines";
			if (mInvalidChecksums == 0)
			{
				text += " · all checksums valid";
			}
			else
			{
				text += " · " + mInvalidChecksums + " checksum problem(s) — see Raw data";
			}
			if (mPath.EndsWith(".bak", StringComparison.OrdinalIgnoreCase))
			{
				text += " · this is the backup file (use Save as… to restore it)";
			}
			mHeaderStatus.Text = text;
		}

		private void UpdateChecksumSummary()
		{
			if (mProfile == null)
			{
				mStatusKeys.Text = string.Empty;
				return;
			}
			int bad = 0;
			int values = 0;
			for (int i = 0; i < mProfile.Entries.Count; i++)
			{
				string key = mProfile.Entries[i].Key;
				if (SaveFile.IsTechnicalKey(key))
				{
					continue;
				}
				values++;
				ChecksumReport report = mProfile.InspectChecksum(key);
				if (!report.ChecksumMatches || report.Problem != null)
				{
					bad++;
				}
			}
			mInvalidChecksums = bad;
			mStatusKeys.Text = values + " values · " +
				(bad == 0 ? "checksums OK" : bad + " checksum problem(s)") +
				" · key table 30 entries";
			mStatusKeys.ForeColor = bad == 0 ? Color.ForestGreen : Color.Firebrick;
		}

		private void UpdateResetPanel()
		{
			bool pending = false;
			if (mPath != null)
			{
				string folder = Path.GetDirectoryName(mPath);
				pending = File.Exists(Path.Combine(folder, "FangzHD.reset"));
			}
			mResetPanel.Visible = pending;
		}

		private void DeleteResetMarker()
		{
			if (mPath == null)
			{
				return;
			}
			string marker = Path.Combine(Path.GetDirectoryName(mPath), "FangzHD.reset");
			if (!File.Exists(marker))
			{
				UpdateResetPanel();
				return;
			}
			if (MessageBox.Show(this,
				"Delete FangzHD.reset so the game keeps this profile at the next launch?",
				AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
			{
				return;
			}
			try
			{
				File.Delete(marker);
				UpdateResetPanel();
				mStatusDirty.Text = "Reset marker deleted";
			}
			catch (Exception e)
			{
				MessageBox.Show(this, "The reset marker could not be deleted:\n\n" + e.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void RebuildRawGrid()
		{
			if (mRawGrid == null)
			{
				return;
			}
			mRawGrid.Rows.Clear();
			if (mProfile == null)
			{
				return;
			}
			bool showTech = mRawShowTech.Checked;
			string filter = mRawFilter.Text.Trim();
			for (int i = 0; i < mProfile.Entries.Count; i++)
			{
				SaveEntry entry = mProfile.Entries[i];
				bool technical = SaveFile.IsTechnicalKey(entry.Key);
				if (technical && !showTech)
				{
					continue;
				}
				string type;
				string value;
				string state;
				string details = string.Empty;
				if (entry.Key.EndsWith("_checksum", StringComparison.Ordinal))
				{
					type = "md5";
					value = mProfile.GetDisplayValue(entry.Key);
					state = "—";
				}
				else if (entry.Key.EndsWith("_used_key", StringComparison.Ordinal))
				{
					type = "index";
					int index;
					value = mProfile.GetDisplayValue(entry.Key);
					if (mProfile.TryGetInt(entry.Key, out index) && index >= 0 && index < SaveFile.KeyTable.Length)
					{
						value += "  (" + SaveFile.KeyTable[index] + ")";
					}
					state = "—";
				}
				else
				{
					SaveValueType parsed;
					string data;
					if (SaveFile.TryParseRaw(entry.Raw, out parsed, out data))
					{
						type = parsed == SaveValueType.Int ? "int" : parsed == SaveValueType.Float ? "float" : "string";
					}
					else
					{
						type = "?";
					}
					value = mProfile.GetDisplayValue(entry.Key);
					ChecksumReport report = mProfile.InspectChecksum(entry.Key);
					if (report.ChecksumMatches && report.Problem == null)
					{
						state = "OK";
					}
					else if (!report.ChecksumPresent)
					{
						state = "no checksum";
					}
					else if (!report.UsedKeyPresent || !report.UsedKeyValid)
					{
						state = "bad key index";
					}
					else if (!report.ChecksumMatches)
					{
						state = "MISMATCH";
					}
					else
					{
						state = report.Problem ?? "problem";
					}
					if (report.Expected != null && report.Actual != null && !report.ChecksumMatches)
					{
						details = "Stored:   " + report.Actual + "\nExpected: " + report.Expected;
					}
					else
					{
						details = report.Problem ?? string.Empty;
					}
				}

				if (filter.Length > 0 &&
					entry.Key.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 &&
					(value == null || value.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0))
				{
					continue;
				}

				int rowIndex = mRawGrid.Rows.Add(entry.Key, type, value, state);
				DataGridViewRow row = mRawGrid.Rows[rowIndex];
				if (!technical && state != "OK")
				{
					row.DefaultCellStyle.BackColor = Color.MistyRose;
				}
				row.Cells[3].ToolTipText = details;
			}
		}

		private void VerifyChecksums()
		{
			if (mProfile == null)
			{
				return;
			}
			int values = 0;
			int bad = 0;
			StringBuilder details = new StringBuilder();
			for (int i = 0; i < mProfile.Entries.Count; i++)
			{
				string key = mProfile.Entries[i].Key;
				if (SaveFile.IsTechnicalKey(key))
				{
					continue;
				}
				values++;
				ChecksumReport report = mProfile.InspectChecksum(key);
				if (report.ChecksumMatches && report.Problem == null)
				{
					continue;
				}
				bad++;
				if (bad <= 20)
				{
					details.Append("  ");
					details.Append(key);
					details.Append(": ");
					details.Append(report.Problem ?? "checksum mismatch");
					details.Append('\n');
				}
			}
			UpdateChecksumSummary();
			if (bad == 0)
			{
				MessageBox.Show(this, "All " + values + " values have valid checksums.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			string message = bad + " of " + values + " values will be ignored by the game:\n\n" + details.ToString();
			if (bad > 20)
			{
				message += "  …and " + (bad - 20) + " more.\n";
			}
			message += "\nUse Tools → Repair invalid checksums to fix them.";
			MessageBox.Show(this, message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
		}

		private void RepairChecksums()
		{
			if (mProfile == null)
			{
				return;
			}
			int repaired = mProfile.RepairAllChecksums();
			UpdateChecksumSummary();
			RebuildRawGrid();
			if (repaired == 0)
			{
				MessageBox.Show(this, "Every checksum already matches its value.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			MarkDirty();
			MessageBox.Show(this, "Repaired " + repaired + " checksum(s). Save the profile to keep the repair.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private void OpenFile()
		{
			if (!ConfirmDiscard())
			{
				return;
			}
			OpenFileDialog dialog = new OpenFileDialog();
			dialog.Title = "Open Fangz HD profile";
			dialog.Filter = "Fangz HD profile (FangzHD.save)|FangzHD.save|Profile files (*.save;*.bak)|*.save;*.bak|All files (*.*)|*.*";
			if (mPath != null)
			{
				dialog.InitialDirectory = Path.GetDirectoryName(mPath);
			}
			else
			{
				string found = FindDefaultSave();
				if (found != null)
				{
					dialog.InitialDirectory = Path.GetDirectoryName(found);
				}
			}
			dialog.FileName = "FangzHD.save";
			if (dialog.ShowDialog(this) == DialogResult.OK)
			{
				ReloadProfile(dialog.FileName, false);
			}
		}

		private void OpenBackup()
		{
			string basePath = mPath;
			if (basePath == null)
			{
				basePath = FindDefaultSave();
			}
			if (basePath == null)
			{
				MessageBox.Show(this, "Open FangzHD.save first, or locate the game folder manually.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			string backup = basePath + ".bak";
			if (!File.Exists(backup))
			{
				MessageBox.Show(this, "No backup found at:\n\n" + backup, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			if (ConfirmDiscard())
			{
				ReloadProfile(backup, false);
			}
		}

		private bool ConfirmDiscard()
		{
			if (!mDirty)
			{
				return true;
			}
			DialogResult answer = MessageBox.Show(this, "Discard the unsaved changes?", AppTitle, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
			return answer == DialogResult.Yes;
		}

		private void SetNoProfile()
		{
			mTabs.Enabled = false;
			mSaveButton.Enabled = false;
			mPathBox.Text = string.Empty;
			mHeaderStatus.Text = "No profile loaded. Use File → Open… or place the editor next to FangzHD_Data.";
			mStatusKeys.Text = string.Empty;
			mStatusDirty.Text = "No profile loaded";
			mStatusDirty.ForeColor = SystemColors.ControlText;
			UpdateDirty();
		}

		private void ShowAbout()
		{
			MessageBox.Show(this,
				AppTitle + "\n\n" +
				"Edits the profile saved by Fangz HD in FangzHD_Data\\FangzHD.save.\n" +
				"Values are re-checksummed with the same key table and MD5 recipe as EncryptedPlayerPrefs.\n\n" +
				"Close the game before saving. The editor writes a timestamped .editor-*.bak copy next to the profile; the game's own FangzHD.save.bak is never overwritten.\n\n" +
				"Unknown keys are preserved untouched.",
				AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private void OnFormClosing(object sender, FormClosingEventArgs e)
		{
			if (!mDirty)
			{
				return;
			}
			DialogResult answer = MessageBox.Show(this, "Save the changes before closing?", AppTitle, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
			if (answer == DialogResult.Cancel)
			{
				e.Cancel = true;
				return;
			}
			if (answer == DialogResult.Yes && !SaveProfile(false))
			{
				e.Cancel = true;
			}
		}

		private static string FindDefaultSave()
		{
			string exeDir = AppDomain.CurrentDomain.BaseDirectory;
			List<string> candidates = new List<string>();
			candidates.Add(Path.Combine(exeDir, "FangzHD_Data", "FangzHD.save"));
			candidates.Add(Path.Combine(exeDir, "FangzHD.save"));
			candidates.Add(Path.GetFullPath(Path.Combine(exeDir, @"..\FangzHD_Data\FangzHD.save")));
			candidates.Add(Path.GetFullPath(Path.Combine(exeDir, @"..\..\FangzHD_Data\FangzHD.save")));
			// The release zips extract to sibling folders, FangzHD\ and
			// FangzHD_SaveEditor\, so look into the player folder next door.
			candidates.Add(Path.GetFullPath(Path.Combine(exeDir, @"..\FangzHD\FangzHD_Data\FangzHD.save")));
			candidates.Add(Path.GetFullPath(Path.Combine(exeDir, @"..\..\FangzHD\FangzHD_Data\FangzHD.save")));
			candidates.Add(Path.GetFullPath(Path.Combine(exeDir, @"..\..\..\FangzHD\FangzHD_Data\FangzHD.save")));
			candidates.Add(Path.GetFullPath(Path.Combine(exeDir, @"..\..\Build\FangzHD_Data\FangzHD.save")));
			candidates.Add(Path.GetFullPath(Path.Combine(exeDir, @"..\..\..\Build\FangzHD_Data\FangzHD.save")));
			string user = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
			candidates.Add(Path.Combine(user, "AppData", "LocalLow", "GameWhizzes", "Fangz HD", "FangzHD.save"));
			for (int i = 0; i < candidates.Count; i++)
			{
				try
				{
					if (File.Exists(candidates[i]))
					{
						return candidates[i];
					}
				}
				catch
				{
				}
			}
			return null;
		}
	}
}
