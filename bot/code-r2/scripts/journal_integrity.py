"""Shared exact-payload integrity checks for 004 and synthetic 028 evidence."""
import hashlib
import json


def decode_record(envelope, sequence, marker):
    if not isinstance(envelope, dict):
        raise ValueError('journal envelope must be an object')
    payload = envelope['payload']
    if not isinstance(payload, str):
        raise ValueError('payload must be an exact UTF-8 JSON string')
    record = json.loads(payload)
    if not isinstance(record, dict):
        raise ValueError('journal payload must be an object')
    sha = hashlib.sha256(payload.encode('utf-8')).hexdigest()
    errors = []
    if sha != envelope.get('sha256'):
        errors.append('payload hash mismatch')
    if envelope.get('sequence') != sequence or record.get('sequence') != sequence:
        errors.append('journal sequence mismatch')
    if marker is None or marker.get('sequence') != sequence or marker.get('sha256') != sha:
        errors.append('console marker mismatch')
    return record, errors
