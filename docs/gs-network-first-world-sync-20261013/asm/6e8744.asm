
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006e8744:
  6e8744:	55                   	push   rbp
  6e8745:	48 89 e5             	mov    rbp,rsp
  6e8748:	48 83 ec 20          	sub    rsp,0x20
  6e874c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6e8750:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  6e8757:	eb 23                	jmp    6e877c
  6e8759:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6e875d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6e8760:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6e8763:	48 98                	cdqe
  6e8765:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  6e876c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6e8770:	48 89 c7             	mov    rdi,rax
  6e8773:	e8 5a 47 ff ff       	call   6dced2
  6e8778:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  6e877c:	48 8b 05 cd 2a 7a 01 	mov    rax,QWORD PTR [rip+0x17a2acd]        # 1e8b250
  6e8783:	8b 00                	mov    eax,DWORD PTR [rax]
  6e8785:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  6e8788:	0f 9f c0             	setg   al
  6e878b:	84 c0                	test   al,al
  6e878d:	75 ca                	jne    6e8759
  6e878f:	c9                   	leave
  6e8790:	c3                   	ret
