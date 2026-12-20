namespace Game1
{
	public class SplashScr : mScreen
	{
		public static int splashScrStat;

		private bool isCheckConnect;

		public static int nData = -1;

		public static int maxData = -1;

		public static SplashScr instance;

		public SplashScr()
		{
			instance = this;
		}

		public static void loadSplashScr()
		{
			splashScrStat = 0;
		}

		public override void update()
		{
			ServerListScreen.updateDeleteData();
			if (splashScrStat == 30 && !isCheckConnect)
			{
				isCheckConnect = true;
				if (Rms.loadRMSInt("serverchat") != -1)
				{
					GameScr.isPaintChatVip = Rms.loadRMSInt("serverchat") == 0;
				}
				if (Rms.loadRMSInt("isPlaySound") != -1)
				{
					GameCanvas.isPlaySound = Rms.loadRMSInt("isPlaySound") == 1;
				}
				if (GameCanvas.isPlaySound)
				{
					SoundMn.gI().loadSound(TileMap.mapID);
				}
				SoundMn.gI().getStrOption();
				ServerListScreen.LoadIP();
			}
			splashScrStat++;
			if (splashScrStat >= 150)
			{
				if (Session_ME.gI().isConnected())
				{
					ServerListScreen.loadScreen = true;
					GameCanvas.serverScreen.switchToMe();
				}
				else
				{
					mSystem.onDisconnected();
				}
			}
		}

		public static void loadIP()
		{
			ServerListScreen.ipSelect = 0;
			GameMidlet.IP = ServerListScreen.ServerAddress;
			GameMidlet.PORT = ServerListScreen.ServerPort;
			GameMidlet.LANGUAGE = 0;
			mResources.loadLanguague(0);
			LoginScr.serverName = ServerListScreen.nameServer[0];
			GameCanvas.connect();
		}

		public override void paint(mGraphics g)
		{
			if (ModFunc.imgLogoBig != null && splashScrStat < 30)
			{
				g.setColor(0);
				g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
				ModFunc.PaintLogoGif(g, GameCanvas.w / 2, GameCanvas.h / 2, 3);
			}
			if (nData != -1)
			{
				g.setColor(0);
				g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
				ModFunc.PaintLogoGif(g, GameCanvas.w / 2, GameCanvas.h / 2 - 24, StaticObj.BOTTOM_HCENTER);
				if (ServerListScreen.cmdDeleteRMS != null)
				{
					mFont.tahoma_7_white.drawStringBorder(g, mResources.xoadulieu, GameCanvas.w - 2, GameCanvas.h - 15, 1, mFont.tahoma_7_grey);
				}
				GameCanvas.paintShukiren(GameCanvas.hw, GameCanvas.h / 2 + 24, g);
				mFont.tahoma_7b_white.drawString(g, mResources.downloading_data + nData * 100 / maxData + "%", GameCanvas.w / 2, GameCanvas.h / 2, 2);
			}
			else if (splashScrStat >= 30)
			{
				g.setColor(0);
				g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
				GameCanvas.paintShukiren(GameCanvas.hw, GameCanvas.hh, g);
				if (ServerListScreen.cmdDeleteRMS != null)
				{
					mFont.tahoma_7_white.drawStringBorder(g, mResources.xoadulieu, GameCanvas.w - 2, GameCanvas.h - 15, 1, mFont.tahoma_7_grey);
				}
			}
		}

		public static void LoadImg()
		{
			ModFunc.LoadLogoImages();
			ModFunc.LoadTickImages();
			ModFunc.LoadLogoGif();
			ModFunc.LoadImgMenuChat();
			ModFunc.LoadLogoGifMenu();
		}
	}
}
