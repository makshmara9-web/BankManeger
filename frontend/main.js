const { app, BrowserWindow } = require("electron");

function CreateWindow() {
  const win = new BrowserWindow({
    width: 640,
    height: 480,
  });
  win.loadFile("index.html");
}

app.whenReady().then(CreateWindow);

app.on("window-all-closed", () => {
  if (process.platform !== "darwin") app.quit();
});
