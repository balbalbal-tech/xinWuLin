
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000650160:
  650160:	55                   	push   rbp
  650161:	48 89 e5             	mov    rbp,rsp
  650164:	53                   	push   rbx
  650165:	48 83 ec 28          	sub    rsp,0x28
  650169:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  65016d:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  650170:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  650173:	c6 45 e0 32          	mov    BYTE PTR [rbp-0x20],0x32
  650177:	c6 45 e1 1c          	mov    BYTE PTR [rbp-0x1f],0x1c
  65017b:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  65017e:	89 45 e2             	mov    DWORD PTR [rbp-0x1e],eax
  650181:	48 8b 05 40 e3 83 01 	mov    rax,QWORD PTR [rip+0x183e340]        # 1e8e4c8
  650188:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  65018f:	48 85 c0             	test   rax,rax
  650192:	74 21                	je     6501b5
  650194:	48 8b 05 2d e3 83 01 	mov    rax,QWORD PTR [rip+0x183e32d]        # 1e8e4c8
  65019b:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  6501a2:	48 8d 5d e0          	lea    rbx,[rbp-0x20]
  6501a6:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  6501a9:	ba 06 00 00 00       	mov    edx,0x6
  6501ae:	48 89 de             	mov    rsi,rbx
  6501b1:	89 cf                	mov    edi,ecx
  6501b3:	ff d0                	call   rax
  6501b5:	48 83 c4 28          	add    rsp,0x28
  6501b9:	5b                   	pop    rbx
  6501ba:	c9                   	leave
  6501bb:	c3                   	ret
