from __future__ import annotations

import uvicorn
from api.footwear import health_check_route
from api.footwear import footwear_embedding
from api.footwear import footwear_similarity
from fastapi.middleware.cors import CORSMiddleware
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware


app = FastAPI(title='Footwear Similarity', version='1.0.0')


# add middleware to generate correlation id
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

app.include_router(
    health_check_route,
    tags=['Health Check'],
)

app.include_router(
    footwear_embedding,
    tags=['Footwear Embedding'],
)
app.include_router(
    footwear_similarity,
    tags=['Footwear Similarity'],
)

if __name__ == '__main__':
    uvicorn.run("main:app", host="0.0.0.0", port=8000, reload=True)