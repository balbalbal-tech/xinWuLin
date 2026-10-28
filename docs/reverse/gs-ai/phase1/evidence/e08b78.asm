
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e08b78:
  e08b78:	55                   	push   rbp
  e08b79:	48 89 e5             	mov    rbp,rsp
  e08b7c:	48 83 ec 20          	sub    rsp,0x20
  e08b80:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  e08b84:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e08b88:	48 89 c7             	mov    rdi,rax
  e08b8b:	e8 36 22 75 ff       	call   55adc6
  e08b90:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e08b94:	48 8b 15 cd 1d 08 01 	mov    rdx,QWORD PTR [rip+0x1081dcd]        # 1e8a968
  e08b9b:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  e08b9f:	48 89 10             	mov    QWORD PTR [rax],rdx
  e08ba2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e08ba6:	48 83 c0 10          	add    rax,0x10
  e08baa:	ba c0 00 00 00       	mov    edx,0xc0
  e08baf:	be 00 00 00 00       	mov    esi,0x0
  e08bb4:	48 89 c7             	mov    rdi,rax
  e08bb7:	e8 ac 26 64 ff       	call   44b268
  e08bbc:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  e08bc3:	eb 16                	jmp    e08bdb
  e08bc5:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  e08bc8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e08bcc:	48 63 d2             	movsxd rdx,edx
  e08bcf:	c7 44 90 08 ff ff ff 	mov    DWORD PTR [rax+rdx*4+0x8],0xffffffff
  e08bd6:	ff 
  e08bd7:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  e08bdb:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  e08bdf:	0f 9e c0             	setle  al
  e08be2:	84 c0                	test   al,al
  e08be4:	75 df                	jne    e08bc5
  e08be6:	c9                   	leave
  e08be7:	c3                   	ret
