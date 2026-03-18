Làm thế nào để set up level?
B1: Kéo 1 prefab level từ trong folder GameLevel vào scene và unprefab
B2: Điều chỉnh Size của grid trong GridManager được gán vào level
B3: Tùy vào level được thiết kế như nào, có 2 loại land là fixedLand và normalLand, kéo 2 prefab này vào để fill hết các ô trong grid
B4: Tùy vào level được thiết kế, có 2 loại ống là normalPipe là FixedPipe, kéo ống này từ trong prefabs vào scene
B5: Cấu tạo của prefabs ống thường là kiểu [RotateParent] -> [Pipe], một số ống dạng thẳng thì chỉ có dạng [Pipe], thì lúc này nhấn để chọn [Pipe] ở trong hierachy hoặc scene, 
sau đó chọn vào land trong scene hoặc trong hierachy đã fill trước đó cần gán pipe này lên. Lúc này pipe sẽ auto snap vào ô tương ứng. 
B6: Nếu pipe đó cần xoay qua hướng khác, chọn [Pipe] chứa script các loại ống nước. Ở đây có một button trong inspector là [Rotate]. Bấm button này là pipe sẽ rotate một góc 90 độ
theo chiều kim đồng hồ.
B7: Sau khi hoàn thành setup, đổi tên và kéo vào folder GameLevel.
B8: Vào folder ScriptableObject, và thêm level này vào, cũng như thêm số bước di chuyển tối đa vào.
b9: Chạy game.

Do hơi tốn thời gian vào việc làm phần setup level nên em đã không đủ thời gian để làm vfx cho các ống nước, lửa cũng như sounds cho game ạ.
