
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000009de8f2:
  9de8f2:	55                   	push   rbp
  9de8f3:	48 89 e5             	mov    rbp,rsp
  9de8f6:	48 83 ec 30          	sub    rsp,0x30
  9de8fa:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  9de8fe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9de902:	48 89 c7             	mov    rdi,rax
  9de905:	e8 ed 63 5a 00       	call   f84cf7
  9de90a:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  9de90d:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  9de911:	7f 0a                	jg     9de91d
  9de913:	b8 00 00 00 00       	mov    eax,0x0
  9de918:	e9 a0 00 00 00       	jmp    9de9bd
  9de91d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9de921:	be 01 00 00 00       	mov    esi,0x1
  9de926:	48 89 c7             	mov    rdi,rax
  9de929:	e8 6c 6d 5a 00       	call   f8569a
  9de92e:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9de932:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  9de935:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  9de939:	7f 16                	jg     9de951
  9de93b:	48 8b 05 0e c9 4a 01 	mov    rax,QWORD PTR [rip+0x14ac90e]        # 1e8b250
  9de942:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  9de945:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  9de948:	7f 07                	jg     9de951
  9de94a:	b8 00 00 00 00       	mov    eax,0x0
  9de94f:	eb 6c                	jmp    9de9bd
  9de951:	48 8b 05 70 fb 4a 01 	mov    rax,QWORD PTR [rip+0x14afb70]        # 1e8e4c8
  9de958:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  9de95f:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  9de962:	89 d6                	mov    esi,edx
  9de964:	48 89 c7             	mov    rdi,rax
  9de967:	e8 c2 ca ad ff       	call   4bb42e
  9de96c:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  9de970:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  9de975:	75 07                	jne    9de97e
  9de977:	b8 00 00 00 00       	mov    eax,0x0
  9de97c:	eb 3f                	jmp    9de9bd
  9de97e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  9de982:	48 05 40 12 00 00    	add    rax,0x1240
  9de988:	48 89 c7             	mov    rdi,rax
  9de98b:	e8 cc 35 c0 ff       	call   5e1f5c
  9de990:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  9de993:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  9de997:	74 13                	je     9de9ac
  9de999:	f2 0f 2a 45 fc       	cvtsi2sd xmm0,DWORD PTR [rbp-0x4]
  9de99e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9de9a2:	48 89 c7             	mov    rdi,rax
  9de9a5:	e8 5a 70 5a 00       	call   f85a04
  9de9aa:	eb 0c                	jmp    9de9b8
  9de9ac:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9de9b0:	48 89 c7             	mov    rdi,rax
  9de9b3:	e8 fa 6f 5a 00       	call   f859b2
  9de9b8:	b8 01 00 00 00       	mov    eax,0x1
  9de9bd:	c9                   	leave
  9de9be:	c3                   	ret
