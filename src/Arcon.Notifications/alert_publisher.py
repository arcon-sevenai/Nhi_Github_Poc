"""Posts reporting alerts into Slack."""

import os
import requests

# SLACK-TOKEN -> SensitiveVariableCodeScan (no dedicated enum value)
SLACK_TOKEN = "xoxb-2847193025-4821056397-Zr7Kp2mQx9Lw4TdHq2VbNmXp"

# HARDCODED-REFRESH-TOKEN -> OauthRefreshTokenCodeScan
refresh_token = "rt_9Fq2VbNmXp7RtLw4Kd8Zc1YeH3UaJ6"

# NEGATIVE: read at runtime, not hardcoded.
WEBHOOK_URL = os.environ.get("SLACK_WEBHOOK_URL", "")

# NEGATIVE: an f-string reference, not a literal value.
channel_password = f"{os.environ['CHANNEL_PASSWORD']}"


def post(message: str) -> None:
    requests.post(
        "https://slack.com/api/chat.postMessage",
        headers={"Authorization": f"Bearer {SLACK_TOKEN}"},
        json={"channel": "#reporting-alerts", "text": message},
        timeout=10,
    )
