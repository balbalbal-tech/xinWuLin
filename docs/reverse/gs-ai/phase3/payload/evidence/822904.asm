
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000822904:
  822904:	55                   	push   rbp
  822905:	48 89 e5             	mov    rbp,rsp
  822908:	48 83 ec 10          	sub    rsp,0x10
  82290c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  822910:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  822914:	48 89 c7             	mov    rdi,rax
  822917:	e8 5c 62 5e 00       	call   e08b78
  82291c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  822920:	48 8b 15 61 7c 66 01 	mov    rdx,QWORD PTR [rip+0x1667c61]        # 1e8a588
  822927:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  82292b:	48 89 10             	mov    QWORD PTR [rax],rdx
  82292e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  822932:	48 c7 40 20 49 00 00 	mov    QWORD PTR [rax+0x20],0x49
  822939:	00 
  82293a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  82293e:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  822945:	00 
  822946:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  82294a:	48 c7 40 30 61 00 00 	mov    QWORD PTR [rax+0x30],0x61
  822951:	00 
  822952:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  822956:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  82295d:	00 
  82295e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  822962:	48 c7 40 50 79 00 00 	mov    QWORD PTR [rax+0x50],0x79
  822969:	00 
  82296a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  82296e:	48 c7 40 58 00 00 00 	mov    QWORD PTR [rax+0x58],0x0
  822975:	00 
  822976:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  82297a:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0xc1
  822981:	c1 00 00 00 
  822985:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  822989:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  822990:	00 00 00 00 
  822994:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  822998:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xc9
  82299f:	c9 00 00 00 
  8229a3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  8229a7:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  8229ae:	00 00 00 00 
  8229b2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  8229b6:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xa9
  8229bd:	a9 00 00 00 
  8229c1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  8229c5:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  8229cc:	00 00 00 00 
  8229d0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  8229d4:	48 c7 80 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],0xe1
  8229db:	e1 00 00 00 
  8229df:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  8229e3:	48 c7 80 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],0x0
  8229ea:	00 00 00 00 
  8229ee:	c9                   	leave
  8229ef:	c3                   	ret
