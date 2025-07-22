// server.js
const express = require('express');
const fetch = require('node-fetch');
const dotenv = require('dotenv');
const fs = require('fs');
dotenv.config();

const app = express();
const PORT = process.env.PORT || 3000;

const ENV_PATH = '.env';
const LOG_PATH = 'token-refresh.log';
let refreshToken = process.env.REFRESH_TOKEN;
const clientId = process.env.CLIENT_ID;
const clientSecret = process.env.CLIENT_SECRET;

if (!clientId || !clientSecret || !refreshToken)
{
  console.error("Missing environment variables: CLIENT_ID, CLIENT_SECRET, or REFRESH_TOKEN");
  process.exit(1);
}

function updateRefreshTokenInEnv(newToken)
{
  const envContent = fs.readFileSync(ENV_PATH, 'utf-8');
  const updatedContent = envContent.replace(/REFRESH_TOKEN=.*/g, `REFRESH_TOKEN=${newToken}`);
  fs.writeFileSync(ENV_PATH, updatedContent, 'utf-8');

  const logEntry = `${new Date().toISOString()} - Refresh token updated\n`;
  fs.appendFileSync(LOG_PATH, logEntry, 'utf-8');
}

app.get('/token', async (req, res) =>
{
  console.log(`[${new Date().toISOString()}] /token endpoint was called`);
  const requestLog = `${new Date().toISOString()} - Token requested\n`;
  fs.appendFileSync(LOG_PATH, requestLog, 'utf-8');

  try
  {
    const params = new URLSearchParams({
      grant_type: 'refresh_token',
      refresh_token: refreshToken,
      client_id: clientId,
      client_secret: clientSecret
    });

    const response = await fetch('https://id.twitch.tv/oauth2/token', {
      method: 'POST',
      body: params
    });

    const json = await response.json();

    if (json.access_token)
    {
      refreshToken = json.refresh_token; // Rotate refresh token in memory
      updateRefreshTokenInEnv(refreshToken); // Save it to disk and log
      res.json({ access_token: json.access_token });
    }
    else
    {
      console.error("Failed to refresh token:", json);
      res.status(500).json({ error: 'Token refresh failed', detail: json });
    }
  }
  catch (err)
  {
    console.error("Unexpected error while refreshing token:", err);
    res.status(500).json({ error: 'Internal server error' });
  }
});

app.listen(PORT, '0.0.0.0', () =>
{
  console.log(`Twitch token server running on port ${PORT}`);
});
