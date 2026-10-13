
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000096a6e6 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c3fb>:
  96a6e6:	55                   	push   rbp
  96a6e7:	48 89 e5             	mov    rbp,rsp
  96a6ea:	48 83 ec 30          	sub    rsp,0x30
  96a6ee:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  96a6f2:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  96a6f6:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  96a6fa:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  96a6fe:	48 89 c7             	mov    rdi,rax
  96a701:	e8 d6 f7 b4 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  96a706:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  96a709:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  96a70d:	48 89 c7             	mov    rdi,rax
  96a710:	e8 c7 f7 b4 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  96a715:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  96a718:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  96a71b:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  96a71e:	7d 0e                	jge    96a72e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c443>
  96a720:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  96a723:	c1 e0 10             	shl    eax,0x10
  96a726:	03 45 f8             	add    eax,DWORD PTR [rbp-0x8]
  96a729:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  96a72c:	eb 0c                	jmp    96a73a <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c44f>
  96a72e:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  96a731:	c1 e0 10             	shl    eax,0x10
  96a734:	03 45 fc             	add    eax,DWORD PTR [rbp-0x4]
  96a737:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  96a73a:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  96a73d:	c9                   	leave
  96a73e:	c3                   	ret
