from __future__ import annotations

import io
import cv2
import numpy as np
import pandas as pd
from PIL import Image
from fastapi import File
from fastapi import APIRouter
from fastapi import status
from fastapi import UploadFile
from fastapi.responses import JSONResponse
from app.footwear_emb import FootwearEmbService
from utils import parse_vector, cosine_similarity


try:
    emb_service = FootwearEmbService(weight_path='weights/embedding_model.keras')
except Exception as e:
    print(f"Lỗi khởi tạo Service: {e}")
    emb_service = None

health_check_route = APIRouter(prefix="/v1")
@health_check_route.get("/", status_code=status.HTTP_200_OK)
async def health_check():
    return JSONResponse(
        status_code=status.HTTP_200_OK,
        content={"status": "ok"}
    )
    
footwear_embedding = APIRouter(prefix="/v1")
@footwear_embedding.post("/embedding", status_code=status.HTTP_200_OK)
async def get_footwear_embedding(file: UploadFile = File(...)):
    """API lấy embedding của ảnh giày dép"""
    try:
        img_bytes = await file.read()
        # PIL/Pillow hỗ trợ AVIF từ version 8.3.0+, Pillow 12.0.0 đã hỗ trợ đầy đủ
        try:
            img_pil = Image.open(io.BytesIO(img_bytes)).convert("RGB")
        except Exception as img_error:
            return JSONResponse(
                status_code=status.HTTP_400_BAD_REQUEST,
                content={"error": f"Không thể đọc file ảnh. Định dạng có thể không được hỗ trợ hoặc file bị hỏng: {str(img_error)}"}
            )
        img = np.array(img_pil)

        embedding = emb_service.get_embedding(
            image=img
        )

        return JSONResponse(
            status_code=status.HTTP_200_OK,
            content={"embedding": embedding.tolist()}
        )
    except Exception as e:
        return JSONResponse(
            status_code=status.HTTP_500_INTERNAL_SERVER_ERROR,
            content={"error": str(e)}
        )

footwear_similarity = APIRouter(prefix="/v1")
@footwear_similarity.post("/similarity", status_code=status.HTTP_200_OK)
async def get_footwear_similarity(file: UploadFile = File(...), top_k: int = 1) -> int:
    """Lấy các giày dép tương đồng dựa trên embedding"""
    try:
        img_bytes = await file.read()
        # PIL/Pillow hỗ trợ AVIF từ version 8.3.0+, Pillow 12.0.0 đã hỗ trợ đầy đủ
        try:
            img_pil = Image.open(io.BytesIO(img_bytes)).convert("RGB")
        except Exception as img_error:
            return JSONResponse(
                status_code=status.HTTP_400_BAD_REQUEST,
                content={"error": f"Không thể đọc file ảnh. Định dạng có thể không được hỗ trợ hoặc file bị hỏng: {str(img_error)}"}
            )
        img = np.array(img_pil)

        embedding = emb_service.get_embedding(
            image=img
        )
        
        list_footwear = pd.read_csv("product_embeddings_avg.csv")
        list_id = []
        vec1 = np.array(embedding)
        for pid, emb_str in zip(list_footwear["id"], list_footwear["embedding"]):
            vec2 = parse_vector(emb_str)
            sim = cosine_similarity(vec1, vec2)
            list_id.append((pid, sim))

        # sort giảm dần theo similarity
        list_id = sorted(list_id, key=lambda x: x[1], reverse=True)[:top_k]
        output = [{"id": int(pid), "similarity": float(sim)} for pid, sim in list_id
                  ]
        return JSONResponse(
            status_code=status.HTTP_200_OK,
            content={"ids": output}
        )
    except Exception as e:
        return JSONResponse(
            status_code=status.HTTP_500_INTERNAL_SERVER_ERROR,
            content={"error": str(e)}
        )
        
