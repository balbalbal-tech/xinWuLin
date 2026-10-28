
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000056d804:
  56d804:	55                   	push   rbp
  56d805:	48 89 e5             	mov    rbp,rsp
  56d808:	48 83 ec 10          	sub    rsp,0x10
  56d80c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  56d810:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  56d814:	48 89 c7             	mov    rdi,rax
  56d817:	e8 5c b3 89 00       	call   e08b78
  56d81c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  56d820:	48 8b 15 29 c2 91 01 	mov    rdx,QWORD PTR [rip+0x191c229]        # 1e89a50
  56d827:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  56d82b:	48 89 10             	mov    QWORD PTR [rax],rdx
  56d82e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  56d832:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xb9
  56d839:	b9 00 00 00 
  56d83d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  56d841:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  56d848:	00 00 00 00 
  56d84c:	c9                   	leave
  56d84d:	c3                   	ret
