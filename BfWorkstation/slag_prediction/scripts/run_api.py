from __future__ import annotations

import os
import sys
from pathlib import Path

import uvicorn


ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "src"))


if __name__ == "__main__":
    uvicorn.run(
        "slag_prediction.api:app",
        host=os.environ.get("SLAG_API_HOST", "0.0.0.0"),
        port=int(os.environ.get("SLAG_API_PORT", "8000")),
        reload=False,
    )
