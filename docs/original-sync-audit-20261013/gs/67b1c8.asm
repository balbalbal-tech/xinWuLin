
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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
  67b211:	48 8d 35 68 27 d3 00 	lea    rsi,[rip+0xd32768]        # 13ad980
  67b218:	48 8b 05 81 20 81 01 	mov    rax,QWORD PTR [rip+0x1812081]        # 1e8d2a0
  67b21f:	48 89 c7             	mov    rdi,rax
  67b222:	e8 65 b2 07 00       	call   6f648c
  67b227:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  67b22b:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  67b230:	75 18                	jne    67b24a
  67b232:	48 8d 35 77 27 d3 00 	lea    rsi,[rip+0xd32777]        # 13ad9b0
  67b239:	bf 04 00 00 01       	mov    edi,0x1000004
  67b23e:	b8 00 00 00 00       	mov    eax,0x0
  67b243:	e8 54 50 8e 00       	call   f6029c
  67b248:	eb 5a                	jmp    67b2a4
  67b24a:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  67b251:	48 8d 55 e4          	lea    rdx,[rbp-0x1c]
  67b255:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  67b259:	48 89 d6             	mov    rsi,rdx
  67b25c:	48 89 c7             	mov    rdi,rax
  67b25f:	e8 ea c6 8e 00       	call   f6794e
  67b264:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  67b268:	48 8b 00             	mov    rax,QWORD PTR [rax]
  67b26b:	48 83 c0 38          	add    rax,0x38
  67b26f:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  67b272:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  67b276:	48 8d 0d 69 20 d3 00 	lea    rcx,[rip+0xd32069]        # 13ad2e6
  67b27d:	ba 00 00 00 00       	mov    edx,0x0
  67b282:	48 8d 35 75 27 d3 00 	lea    rsi,[rip+0xd32775]        # 13ad9fe
  67b289:	48 89 c7             	mov    rdi,rax
  67b28c:	b8 00 00 00 00       	mov    eax,0x0
  67b291:	ff d3                	call   rbx
  67b293:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  67b296:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  67b29a:	89 d6                	mov    esi,edx
  67b29c:	48 89 c7             	mov    rdi,rax
  67b29f:	e8 ea c6 8e 00       	call   f6798e
  67b2a4:	b8 01 00 00 00       	mov    eax,0x1
  67b2a9:	48 83 c4 38          	add    rsp,0x38
  67b2ad:	5b                   	pop    rbx
  67b2ae:	c9                   	leave
  67b2af:	c3                   	ret
