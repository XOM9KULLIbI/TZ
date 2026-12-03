 private void HighlightOnlyOneActiveTab()
        {
            DockPane targetPane = null;
            foreach (DockPane pane in dockPanel.Panes)
            {
                if (pane.IsActivated && pane.DockState == DockState.Document)
                {
                    targetPane = pane;
                    break;
                }
            }

            if (targetPane == null && dockPanel.ActiveDocument != null)
            {
                targetPane = dockPanel.ActiveDocument.DockHandler.Pane;
            }

            SetActiveTabGreen(false);
            foreach (DockPane pane in dockPanel.Panes)
            {
                if (pane != targetPane)
                {
                    foreach (Control ctrl in pane.Controls)
                    {
                        if (ctrl is WeifenLuo.WinFormsUI.Docking.DockPaneStripBase)
                            ctrl.Refresh();
                    }
                }
            }

            if (targetPane != null)
            {
                SetActiveTabGreen(true);
                foreach (Control ctrl in targetPane.Controls)
                {
                    if (ctrl is WeifenLuo.WinFormsUI.Docking.DockPaneStripBase)
                        ctrl.Refresh();
                }
                SetActiveTabGreen(false);
            }
        }

        private void SetActiveTabGreen(bool isGreen)
        {
            var gradient = dockPanel.Skin.DockPaneStripSkin.DocumentGradient.ActiveTabGradient;
            if (isGreen)
            {
                gradient.StartColor = Color.FromArgb(200, 245, 200);
                gradient.EndColor = Color.FromArgb(120, 210, 120);
                gradient.LinearGradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
                gradient.TextColor = Color.Black;
            }
            else
            {
                gradient.StartColor = Color.FromArgb(235, 235, 235);
                gradient.EndColor = Color.FromArgb(215, 215, 215);
                gradient.LinearGradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
                gradient.TextColor = Color.Black;
            }
        }



/////////////////////////////////////
dockPanel.Extender.FloatWindowFactory = new MainFormFloatWindowFactory();

            // По умолчанию в Skin всегда стоит СЕРЫЙ цвет
            SetActiveTabGreen(false);
            // При любом изменении активного окна или документа запускаем отложенную перерисовку
            dockPanel.ActiveContentChanged += (s, e) => BeginInvoke(new Action(HighlightOnlyOneActiveTab));
            dockPanel.ActiveDocumentChanged += (s, e) => BeginInvoke(new Action(HighlightOnlyOneActiveTab));
            dockPanel.ActivePaneChanged += (s, e) => BeginInvoke(new Action(HighlightOnlyOneActiveTab));
