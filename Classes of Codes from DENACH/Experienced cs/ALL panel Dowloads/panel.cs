const { app, BrowserWindow, ipcMain } = require('electron');
const path = require('path');
const fs = require('fs');
const https = require('https');

function createWindow() {
  const win = new BrowserWindow({
    width: 600,
    height: 400,
    webPreferences: {
      nodeIntegration: true,
      contextIsolation: false
    }
  });

  win.loadFile('index.html');
}

ipcMain.on('download-file', (event, url) => {
  const fileName = path.basename(url);
  const filePath = path.join(app.getPath('downloads'), fileName);

  const file = fs.createWriteStream(filePath);
  https.get(url, response => {
    const total = parseInt(response.headers['content-length'], 10);
    let downloaded = 0;

    response.on('data', chunk => {
      downloaded += chunk.length;
      event.sender.send('download-progress', Math.round((downloaded / total) * 100));
    });

    response.pipe(file);

    file.on('finish', () => {
      file.close();
      event.sender.send('download-complete', filePath);
    });
  });
});

app.whenReady().then(createWindow);
