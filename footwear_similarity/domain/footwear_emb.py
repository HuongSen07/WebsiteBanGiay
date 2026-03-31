import numpy as np
from PIL import Image
import io
import tensorflow as tf
from tensorflow.keras.models import Model
from tensorflow.keras.layers import (
    Dense, Dropout, Input, Lambda, GlobalAveragePooling2D
)
from tensorflow.keras.applications import VGG16
from tensorflow.keras import backend as K

class FootwearEmbeddingModel:
    
    def __init__(self, input_shape=(300, 300, 3)):
        self.input_shape = input_shape
        
    def process_image_struct(image_struct, bbox=None, target_size=(300, 300)):
        """Đọc ảnh từ bytes, crop theo bbox và resize"""
        try:
            if isinstance(image_struct, dict) and 'bytes' in image_struct:
                img_bytes = image_struct['bytes']
            elif isinstance(image_struct, bytes):
                img_bytes = image_struct
            else:
                return np.zeros((target_size[0], target_size[1], 3), dtype=np.uint8)

            image = Image.open(io.BytesIO(img_bytes)).convert('RGB')

            if bbox is not None:
                try:
                    left, top, w, h = bbox
                    image = image.crop((left, top, left + w, top + h))
                except: pass 

            image = image.resize(target_size, Image.NEAREST)
            return np.array(image, dtype=np.uint8)
        except:
            return np.zeros((target_size[0], target_size[1], 3), dtype=np.uint8)
        
    def build_embedding_model_structure(self):
        """
        Hàm này copy y hệt cấu trúc lúc bạn train.
        Chỉ lấy phần Embedding Model (Base Network).
        """
        # Base Network
        base = VGG16(include_top=False, weights=None, input_shape=self.input_shape, pooling="avg")
        
        # Tái tạo các lớp Dense y hệt lúc train
        x = Dense(512, activation="relu")(base.output)
        x = Dropout(0.3)(x)
        x = Dense(256)(x)
        
        # Lớp Lambda gây lỗi đây -> Khi build trực tiếp thế này thì không lỗi
        x = Lambda(lambda v: K.l2_normalize(v, axis=1), name="base_network")(x)
        
        model = Model(inputs=base.input, outputs=x, name="base_network")
        return model
