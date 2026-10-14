
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005cdd8a:
  5cdd8a:	55                   	push   rbp
  5cdd8b:	48 89 e5             	mov    rbp,rsp
  5cdd8e:	53                   	push   rbx
  5cdd8f:	48 83 ec 28          	sub    rsp,0x28
  5cdd93:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5cdd97:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5cdd9a:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  5cdd9d:	83 7d d4 01          	cmp    DWORD PTR [rbp-0x2c],0x1
  5cdda1:	0f 85 d4 00 00 00    	jne    5cde7b
  5cdda7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5cddab:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cddb1:	be 03 00 00 00       	mov    esi,0x3
  5cddb6:	48 89 c7             	mov    rdi,rax
  5cddb9:	e8 7c 6a f0 ff       	call   4d483a
  5cddbe:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5cddc1:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  5cddc4:	3b 45 d0             	cmp    eax,DWORD PTR [rbp-0x30]
  5cddc7:	7e 25                	jle    5cddee
  5cddc9:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  5cddcc:	89 c2                	mov    edx,eax
  5cddce:	f7 da                	neg    edx
  5cddd0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5cddd4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cddda:	b9 01 00 00 00       	mov    ecx,0x1
  5cdddf:	be 03 00 00 00       	mov    esi,0x3
  5cdde4:	48 89 c7             	mov    rdi,rax
  5cdde7:	e8 f4 cd 03 00       	call   60abe0
  5cddec:	eb 21                	jmp    5cde0f
  5cddee:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5cddf2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cddf8:	b9 00 00 00 00       	mov    ecx,0x0
  5cddfd:	ba 00 00 00 00       	mov    edx,0x0
  5cde02:	be 03 00 00 00       	mov    esi,0x3
  5cde07:	48 89 c7             	mov    rdi,rax
  5cde0a:	e8 d1 cd 03 00       	call   60abe0
  5cde0f:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  5cde12:	ba f1 19 76 05       	mov    edx,0x57619f1
  5cde17:	89 c8                	mov    eax,ecx
  5cde19:	f7 ea                	imul   edx
  5cde1b:	c1 fa 08             	sar    edx,0x8
  5cde1e:	89 c8                	mov    eax,ecx
  5cde20:	c1 f8 1f             	sar    eax,0x1f
  5cde23:	89 d3                	mov    ebx,edx
  5cde25:	29 c3                	sub    ebx,eax
  5cde27:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5cde2b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cde31:	be 03 00 00 00       	mov    esi,0x3
  5cde36:	48 89 c7             	mov    rdi,rax
  5cde39:	e8 fc 69 f0 ff       	call   4d483a
  5cde3e:	89 c1                	mov    ecx,eax
  5cde40:	ba f1 19 76 05       	mov    edx,0x57619f1
  5cde45:	89 c8                	mov    eax,ecx
  5cde47:	f7 ea                	imul   edx
  5cde49:	c1 fa 08             	sar    edx,0x8
  5cde4c:	89 c8                	mov    eax,ecx
  5cde4e:	c1 f8 1f             	sar    eax,0x1f
  5cde51:	89 d1                	mov    ecx,edx
  5cde53:	29 c1                	sub    ecx,eax
  5cde55:	89 c8                	mov    eax,ecx
  5cde57:	39 c3                	cmp    ebx,eax
  5cde59:	0f 95 c0             	setne  al
  5cde5c:	84 c0                	test   al,al
  5cde5e:	0f 84 e2 00 00 00    	je     5cdf46
  5cde64:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5cde68:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cde6e:	48 89 c7             	mov    rdi,rax
  5cde71:	e8 a6 94 03 00       	call   60731c
  5cde76:	e9 cb 00 00 00       	jmp    5cdf46
  5cde7b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5cde7f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cde85:	be 04 00 00 00       	mov    esi,0x4
  5cde8a:	48 89 c7             	mov    rdi,rax
  5cde8d:	e8 a8 69 f0 ff       	call   4d483a
  5cde92:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5cde95:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5cde98:	3b 45 d0             	cmp    eax,DWORD PTR [rbp-0x30]
  5cde9b:	7e 25                	jle    5cdec2
  5cde9d:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  5cdea0:	89 c2                	mov    edx,eax
  5cdea2:	f7 da                	neg    edx
  5cdea4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5cdea8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cdeae:	b9 01 00 00 00       	mov    ecx,0x1
  5cdeb3:	be 04 00 00 00       	mov    esi,0x4
  5cdeb8:	48 89 c7             	mov    rdi,rax
  5cdebb:	e8 20 cd 03 00       	call   60abe0
  5cdec0:	eb 21                	jmp    5cdee3
  5cdec2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5cdec6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cdecc:	b9 00 00 00 00       	mov    ecx,0x0
  5cded1:	ba 00 00 00 00       	mov    edx,0x0
  5cded6:	be 04 00 00 00       	mov    esi,0x4
  5cdedb:	48 89 c7             	mov    rdi,rax
  5cdede:	e8 fd cc 03 00       	call   60abe0
  5cdee3:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  5cdee6:	ba f1 19 76 05       	mov    edx,0x57619f1
  5cdeeb:	89 c8                	mov    eax,ecx
  5cdeed:	f7 ea                	imul   edx
  5cdeef:	c1 fa 08             	sar    edx,0x8
  5cdef2:	89 c8                	mov    eax,ecx
  5cdef4:	c1 f8 1f             	sar    eax,0x1f
  5cdef7:	89 d3                	mov    ebx,edx
  5cdef9:	29 c3                	sub    ebx,eax
  5cdefb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5cdeff:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cdf05:	be 04 00 00 00       	mov    esi,0x4
  5cdf0a:	48 89 c7             	mov    rdi,rax
  5cdf0d:	e8 28 69 f0 ff       	call   4d483a
  5cdf12:	89 c1                	mov    ecx,eax
  5cdf14:	ba f1 19 76 05       	mov    edx,0x57619f1
  5cdf19:	89 c8                	mov    eax,ecx
  5cdf1b:	f7 ea                	imul   edx
  5cdf1d:	c1 fa 08             	sar    edx,0x8
  5cdf20:	89 c8                	mov    eax,ecx
  5cdf22:	c1 f8 1f             	sar    eax,0x1f
  5cdf25:	89 d1                	mov    ecx,edx
  5cdf27:	29 c1                	sub    ecx,eax
  5cdf29:	89 c8                	mov    eax,ecx
  5cdf2b:	39 c3                	cmp    ebx,eax
  5cdf2d:	0f 95 c0             	setne  al
  5cdf30:	84 c0                	test   al,al
  5cdf32:	74 12                	je     5cdf46
  5cdf34:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5cdf38:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cdf3e:	48 89 c7             	mov    rdi,rax
  5cdf41:	e8 d6 93 03 00       	call   60731c
  5cdf46:	48 83 c4 28          	add    rsp,0x28
  5cdf4a:	5b                   	pop    rbx
  5cdf4b:	c9                   	leave
  5cdf4c:	c3                   	ret
  5cdf4d:	90                   	nop
  5cdf4e:	55                   	push   rbp
  5cdf4f:	48 89 e5             	mov    rbp,rsp
  5cdf52:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5cdf56:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5cdf5a:	8b 80 d8 18 00 00    	mov    eax,DWORD PTR [rax+0x18d8]
  5cdf60:	c9                   	leave
  5cdf61:	c3                   	ret
  5cdf62:	55                   	push   rbp
  5cdf63:	48 89 e5             	mov    rbp,rsp
  5cdf66:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5cdf6a:	48 8b 05 57 05 8c 01 	mov    rax,QWORD PTR [rip+0x18c0557]        # 1e8e4c8
  5cdf71:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5cdf74:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5cdf78:	89 90 d8 18 00 00    	mov    DWORD PTR [rax+0x18d8],edx
  5cdf7e:	c9                   	leave
  5cdf7f:	c3                   	ret
  5cdf80:	55                   	push   rbp
  5cdf81:	48 89 e5             	mov    rbp,rsp
  5cdf84:	48 83 ec 30          	sub    rsp,0x30
  5cdf88:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5cdf8c:	c7 45 e4 01 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x1
  5cdf93:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5cdf97:	48 89 c7             	mov    rdi,rax
  5cdf9a:	e8 69 bf ee ff       	call   4b9f08
  5cdf9f:	89 c2                	mov    edx,eax
  5cdfa1:	48 8b 05 20 05 8c 01 	mov    rax,QWORD PTR [rip+0x18c0520]        # 1e8e4c8
  5cdfa8:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5cdfaf:	89 d6                	mov    esi,edx
  5cdfb1:	48 89 c7             	mov    rdi,rax
  5cdfb4:	e8 83 6f f0 ff       	call   4d4f3c
  5cdfb9:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5cdfbd:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5cdfc2:	0f 84 8c 00 00 00    	je     5ce054
  5cdfc8:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  5cdfcf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5cdfd3:	48 05 a8 03 00 00    	add    rax,0x3a8
  5cdfd9:	be 0a 00 00 00       	mov    esi,0xa
  5cdfde:	48 89 c7             	mov    rdi,rax
  5cdfe1:	e8 96 b9 19 00       	call   76997c
  5cdfe6:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  5cdfe9:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  5cdfed:	7e 65                	jle    5ce054
  5cdfef:	48 8b 05 d2 04 8c 01 	mov    rax,QWORD PTR [rip+0x18c04d2]        # 1e8e4c8
  5cdff6:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5cdffd:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  5ce000:	89 d6                	mov    esi,edx
  5ce002:	48 89 c7             	mov    rdi,rax
  5ce005:	e8 76 5e f2 ff       	call   4f3e80
  5ce00a:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  5ce00e:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  5ce013:	74 3f                	je     5ce054
  5ce015:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ce019:	0f b7 80 92 00 00 00 	movzx  eax,WORD PTR [rax+0x92]
  5ce020:	66 83 f8 06          	cmp    ax,0x6
  5ce024:	75 16                	jne    5ce03c
  5ce026:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ce02a:	0f                   	.byte 0xf
  5ce02b:	b6 80                	mov    dh,0x80
  5ce02d:	d3 00                	rol    DWORD PTR [rax],cl
	...
