
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000067b1c8:
  67b1c8:	55                   	push   rbp
  67b1c9:	48 89 e5             	mov    rbp,rsp
  67b1cc:	53                   	push   rbx
  67b1cd:	48 83 ec 38          	sub    rsp,0x38
  67b1d1:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  67b1d5:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  67b1d9:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  67b1dd:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  67b1e2:	74 06                	je     67b1ea
  67b1e4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  67b1e8:	eb 07                	jmp    67b1f1
  67b1ea:	48 8b 05 8f f5 80 01 	mov    rax,QWORD PTR [rip+0x180f58f]        # 1e8a780
  67b1f1:	48 8b 15 d0 32 81 01 	mov    rdx,QWORD PTR [rip+0x18132d0]        # 1e8e4c8
  67b1f8:	48 89 82 20 0b 13 00 	mov    QWORD PTR [rdx+0x130b20],rax
  67b1ff:	48 8b 05 c2 32 81 01 	mov    rax,QWORD PTR [rip+0x18132c2]        # 1e8e4c8
  67b206:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  67b20a:	48 89 90 28 0b 13 00 	mov    QWORD PTR [rax+0x130b28],rdx
