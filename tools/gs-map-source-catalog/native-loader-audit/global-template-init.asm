
<STATIC_INPUT_ROOT>/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004c77e8:
  4c77e8:	55                   	push   rbp
  4c77e9:	48 89 e5             	mov    rbp,rsp
  4c77ec:	41 54                	push   r12
  4c77ee:	53                   	push   rbx
  4c77ef:	48 81 ec b0 00 00 00 	sub    rsp,0xb0
  4c77f6:	48 89 bd 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rdi
  4c77fd:	48 8d 15 9c 9c e9 00 	lea    rdx,[rip+0xe99c9c]        # 13614a0
  4c7804:	48 8d 35 ae 9c e9 00 	lea    rsi,[rip+0xe99cae]        # 13614b9
  4c780b:	48 8b 05 9e 57 9c 01 	mov    rax,QWORD PTR [rip+0x19c579e]        # 1e8cfb0
  4c7812:	48 89 c7             	mov    rdi,rax
  4c7815:	e8 d2 f6 12 00       	call   5f6eec
