#!/usr/bin/env bash
#
# Provisioning for the reporting workers.
#
# NOTE: values here are deliberately planted for the NHI code scan. They are
# structurally valid but non-functional.

set -euo pipefail

# AWS-ACCESS-KEY -> SensitiveVariableCodeScan (no dedicated enum value)
AWS_ACCESS_KEY_ID=AKIAZR7KP2MQX9LW4TDH
AWS_SECRET_ACCESS_KEY=Hq2VbNmXp9RtLw4Kd8Zc1YeH3UaJ6Kp2mQx9Lw4

# BEARER-TOKEN -> SensitiveVariableCodeScan
curl -sS -H "Authorization: Bearer 9Fq2VbNmXp7RtLw4Kd8Zc1YeH3UaJ6Kp2mQx" \
     https://registry.arcon.internal/v2/images

# BASIC-AUTH -> SensitiveVariableCodeScan
curl -sS -H "Authorization: Basic QWRtaW46WnI3S3AybVF4OUx3NFRkSHEyVmI=" \
     https://artifacts.arcon.internal/api/packages

# NEGATIVE: an environment reference, not a hardcoded secret.
DEPLOY_TOKEN="${DEPLOY_TOKEN}"

# NEGATIVE: a shell variable reference.
REGISTRY_PASSWORD=$REGISTRY_PASSWORD

echo "provisioning complete"
