const { app, BrowserWindow, ipcMain } = require('electron');
const path = require('path');
const fs = require('fs');
const https = require('https');

function createWindow() {
  const win = new BrowserWindow({
    width: 500,
    height: 300,
    webPreferences: {
      nodeIntegration: true,
      contextIsolation: false
    }
  });
  win.loadFile('index.html');
}

ipcMain.on('download', (e, url) => {
  const file = fs.createWriteStream(
    path.join(app.getPath('downloads'), path.basename(url))
  );

  https.get(url, res => {
    const total = res.headers['content-length'];
    let loaded = 0;

    res.on('data', chunk => {
      loaded += chunk.length;
      e.sender.send('progress', Math.floor((loaded / total) * 100));
    });

    res.pipe(file);
    file.on('finish', () => e.sender.send('done'));
  });
});

app.whenReady().then(createWindow);
