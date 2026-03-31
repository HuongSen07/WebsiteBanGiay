import numpy as np
import tensorflow as tf
from tensorflow.keras.applications.vgg16 import preprocess_input
from functools import cached_property
from domain.footwear_emb import FootwearEmbeddingModel    

class FootwearEmbService:
    def __init__(self, weight_path: str = None):
        self.weight_path = weight_path
        self.helper = FootwearEmbeddingModel(input_shape=(300, 300, 3))
    
    @cached_property
    def _load_model(self):
        
        print("🔄 Đang khởi tạo Model và Load Weights...")
        model = self.helper.build_embedding_model_structure()
        try:
            model.load_weights(self.weight_path)
            print("Load Weights thành công!")
        except Exception as e:
            print(f"Load Weights thất bại: {e}")
            return None
        
        return model
        
    def get_embedding(self, image):
        
        embedding_model = self._load_model
        # image = self.model.process_image_struct()
        if embedding_model is None: 
            return np.zeros(256) # Trả về rỗng nếu chưa load model
        img_arr = tf.image.resize(image, (300, 300)).numpy()
            
        # Preprocess
        img_batch = np.expand_dims(img_arr, axis=0)
        img_preprocessed = preprocess_input(img_batch.astype('float32'))
        
        # Predict (Inference)
        return embedding_model.predict(img_preprocessed, verbose=0)[0]