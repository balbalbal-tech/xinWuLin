
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005afb1a:
  5afb1a:	55                   	push   rbp
  5afb1b:	48 89 e5             	mov    rbp,rsp
  5afb1e:	41 55                	push   r13
  5afb20:	41 54                	push   r12
  5afb22:	53                   	push   rbx
  5afb23:	48 81 ec b8 04 00 00 	sub    rsp,0x4b8
  5afb2a:	48 89 bd 88 fb ff ff 	mov    QWORD PTR [rbp-0x478],rdi
  5afb31:	48 8b 05 90 e9 8d 01 	mov    rax,QWORD PTR [rip+0x18de990]        # 1e8e4c8
  5afb38:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5afb3b:	83 e0 07             	and    eax,0x7
  5afb3e:	85 c0                	test   eax,eax
  5afb40:	75 15                	jne    5afb57
  5afb42:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afb49:	48 05 c0 01 00 00    	add    rax,0x1c0
  5afb4f:	48 89 c7             	mov    rdi,rax
  5afb52:	e8 87 d4 05 00       	call   60cfde
