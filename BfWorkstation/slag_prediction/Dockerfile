FROM python:3.12-slim

WORKDIR /app

ENV PYTHONDONTWRITEBYTECODE=1 \
    PYTHONUNBUFFERED=1 \
    PYTHONPATH=/app/src \
    SLAG_MODEL_PATH=/app/models/slag_residual_ridge_v3.joblib

COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt

COPY . .

EXPOSE 8000

CMD ["uvicorn", "slag_prediction.api:app", "--host", "0.0.0.0", "--port", "8000"]
