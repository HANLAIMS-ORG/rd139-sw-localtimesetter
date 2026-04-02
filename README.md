# Local Time Setter 실행 매뉴얼

이 문서는 Local Time Setter (lts.exe) 프로그램을 사용하여  
장비의 로컬 시간을 변경하는 방법을 설명합니다.

컴퓨터를 잘 모르는 사용자도 그대로 따라할 수 있도록  
순서대로 자세하게 작성되어 있습니다.

---

# 1. 준비 사항

작업을 시작하기 전에 반드시 아래를 확인하십시오.

## 1-1. lts.exe 파일 위치 확인

반드시 아래 위치에 파일이 있어야 합니다.

<img width="774" height="451" alt="image" src="https://github.com/user-attachments/assets/1a182605-f8b6-4695-aa46-5f1a5135d1dc" />

/home/pi/lts.exe

## 확인 방법

1. 파일 관리자 실행
2. home 폴더 이동
3. pi 폴더 열기
4. lts.exe 확인

## 정상 예시

- /home/pi/lts.exe 있음 → 정상

## 비정상 예시

- Desktop에 있음 → 잘못됨
- Downloads에 있음 → 잘못됨
- lts.exe (1) → 이름 수정 필요

---

# 2. 터미널 실행

1. 메뉴 클릭
2. Terminal 또는 LXTerminal 실행

실행되면 아래처럼 보임

pi@raspberrypi:~ $

<img width="750" height="457" alt="image" src="https://github.com/user-attachments/assets/b60bc591-0905-45da-bebf-4b5c0a895039" />


---

# 3. 키보드 준비

## 키보드 있음
USB 키보드 연결

## 키보드 없음
화상키보드 실행

<img width="629" height="187" alt="image" src="https://github.com/user-attachments/assets/1f70afa3-dd05-48ac-b9e7-198ec1b735d6" />


---

# 4. 프로그램 실행

터미널에서 아래 입력

cd /home/pi
sudo mono lts.exe

## 주의

- 띄어쓰기 정확히
- sudo 필수
- 비밀번호 입력 시 안 보이는 건 정상

<img width="339" height="61" alt="image" src="https://github.com/user-attachments/assets/6ae59732-cfbc-4b37-b989-64c33ee89355" />


---

# 5. 프로그램 확인

프로그램 창이 뜨면 정상

<img width="744" height="453" alt="image" src="https://github.com/user-attachments/assets/7cf55ae8-3865-47a4-a1bd-71952ef1a37c" />


---

# 6. 현재 시간 불러오기

Load Current 버튼 클릭

→ 현재 시간 자동 입력됨

<img width="127" height="389" alt="image" src="https://github.com/user-attachments/assets/b571643d-d294-463d-a024-e7b3eed1831c" />


---

# 7. 시간 변경

Year / Month / Day / Hour / Minute / Second 수정

예:

2026년 4월 2일 15시 30분

---

# 8. 적용

Apply 버튼 클릭

## 안 될 경우

→ sudo 안 해서 실패

<img width="298" height="382" alt="image" src="https://github.com/user-attachments/assets/f16010f2-26c0-4f0a-84dc-73372c4768b5" />


---

# 9. 종료

창 닫기

---

# 10. 재부팅 (필수)

터미널에서 입력

sudo reboot

또는 메뉴 → Restart

---

# 요약

1. /home/pi/lts.exe 확인
2. 터미널 실행
3. 아래 입력

cd /home/pi
sudo mono lts.exe

4. Load Current
5. 시간 수정
6. Apply
7. 재부팅

---

# 핵심

sudo 안 하면 절대 시간 안 바뀜
