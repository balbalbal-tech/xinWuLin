
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000095d242 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x2ef57>:
  95d242:	55                   	push   rbp
  95d243:	48 89 e5             	mov    rbp,rsp
  95d246:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  95d24a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  95d24e:	8b 40 78             	mov    eax,DWORD PTR [rax+0x78]
  95d251:	c9                   	leave
  95d252:	c3                   	ret
  95d253:	90                   	nop
  95d254:	55                   	push   rbp
  95d255:	48 89 e5             	mov    rbp,rsp
  95d258:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  95d25c:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  95d25f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  95d263:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  95d266:	89 50 78             	mov    DWORD PTR [rax+0x78],edx
  95d269:	c9                   	leave
  95d26a:	c3                   	ret
  95d26b:	90                   	nop
  95d26c:	55                   	push   rbp
  95d26d:	48 89 e5             	mov    rbp,rsp
  95d270:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  95d274:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  95d278:	48 83 c0 7c          	add    rax,0x7c
  95d27c:	c9                   	leave
  95d27d:	c3                   	ret
  95d27e:	48 83 c7 90          	add    rdi,0xffffffffffffff90
  95d282:	eb 00                	jmp    95d284 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x2ef99>
  95d284:	55                   	push   rbp
  95d285:	48                   	rex.W
