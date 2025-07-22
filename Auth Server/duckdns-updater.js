// duckdns-updater.js
const fetch = require('node-fetch');
const fs = require('fs');
const dotenv = require('dotenv');
dotenv.config();

const LOG_PATH = 'duckdns-update.log';
const token = process.env.DUCKDNS_TOKEN;
const domain = process.env.DUCKDNS_DOMAIN;

if (!token || !domain)
{
  console.error("Missing DUCKDNS_TOKEN or DUCKDNS_DOMAIN in .env");
  process.exit(1);
}

function updateDuckDNS()
{
  const url = `https://www.duckdns.org/update?domains=${domain}&token=${token}&ip=`;

  fetch(url)
    .then(res => res.text())
    .then(body =>
    {
      const timestamp = new Date().toISOString();
      const logEntry = `${timestamp} - DuckDNS update response: ${body}\n`;
      fs.appendFileSync(LOG_PATH, logEntry, 'utf-8');
      console.log(`[DuckDNS] ${timestamp} - Response: ${body}`);
    })
    .catch(err =>
    {
      const timestamp = new Date().toISOString();
      const logEntry = `${timestamp} - DuckDNS update failed: ${err.message}\n`;
      fs.appendFileSync(LOG_PATH, logEntry, 'utf-8');
      console.error(`[DuckDNS] ${timestamp} - Error:`, err);
    });
}

// Run every 5 minutes
setInterval(updateDuckDNS, 5 * 60 * 1000);

// Run once immediately
updateDuckDNS();
