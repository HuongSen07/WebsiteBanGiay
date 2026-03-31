import numpy as np

def parse_vector(input_data):
    """
    Chuyển đổi mọi định dạng chuỗi vector về numpy array sạch sẽ.
    """
    try:
        # Nếu đã là numpy array thì trả về luôn
        if isinstance(input_data, np.ndarray):
            return input_data.astype('float32')

        # Chuyển về string nếu chưa phải
        s = str(input_data).strip()

        # --- TRƯỜNG HỢP 1: Dạng Numpy String '[0.1 -0.2 ...]' ---
        if s.startswith('[') and s.endswith(']'):
            # Xóa dấu ngoặc [], xóa xuống dòng \n, thay bằng khoảng trắng
            s = s.replace('[', '').replace(']', '').replace('\n', ' ')
            # Tách bằng khoảng trắng và chuyển sang float
            # if x.strip() để loại bỏ các khoảng trắng thừa
            vec = np.array([float(x) for x in s.split() if x.strip()], dtype=np.float32)
            return vec

        # --- TRƯỜNG HỢP 2: Dạng CSV 'ID,0.1,0.2...' ---
        elif ',' in s:
            parts = s.split(',')
            
            # Kiểm tra phần tử đầu tiên xem có phải là ID không?
            # Thường ID là số nguyên lớn hoặc chuỗi, còn vector là số thập phân nhỏ (0.xxx)
            try:
                # Thử convert cái đầu tiên sang float
                first_val = float(parts[0])
                # Nếu convert được nhưng giá trị quá lớn (ví dụ > 1000) -> Khả năng cao là ID
                if abs(first_val) > 100: 
                    # Bỏ cái đầu, lấy từ cái thứ 2 trở đi
                    vec_values = parts[1:]
                else:
                    # Lấy hết (nếu dữ liệu không có ID)
                    vec_values = parts
            except ValueError:
                # Nếu cái đầu không convert được sang float -> Chắc chắn là ID dạng chuỗi
                vec_values = parts[1:]

            vec = np.array([float(x) for x in vec_values], dtype=np.float32)
            return vec

        else:
            print("Không nhận diện được định dạng!")
            return None

    except Exception as e:
        print(f"Lỗi khi parse: {e}")
        return None
    
def cosine_similarity(vec1, vec2):
    """Tính cosine similarity giữa 2 vector numpy"""
    if vec1 is None or vec2 is None:
        return -1  # Trả về -1 nếu một trong hai vector không hợp lệ
    dot_product = np.dot(vec1, vec2)
    norm_vec1 = np.linalg.norm(vec1)
    norm_vec2 = np.linalg.norm(vec2)
    if norm_vec1 == 0 or norm_vec2 == 0:
        return -1  # Trả về -1 nếu một trong hai vector có chuẩn bằng 0
    return dot_product / (norm_vec1 * norm_vec2)