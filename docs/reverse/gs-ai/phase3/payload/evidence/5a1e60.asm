
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005a1e60:
  5a1e60:	55                   	push   rbp
  5a1e61:	48 89 e5             	mov    rbp,rsp
  5a1e64:	41 55                	push   r13
  5a1e66:	41 54                	push   r12
  5a1e68:	53                   	push   rbx
  5a1e69:	48 83 ec 58          	sub    rsp,0x58
  5a1e6d:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  5a1e71:	48 89 75 90          	mov    QWORD PTR [rbp-0x70],rsi
  5a1e75:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5a1e79:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5a1e7c:	48 83 c0 10          	add    rax,0x10
  5a1e80:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5a1e83:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  5a1e87:	48 89 d7             	mov    rdi,rdx
  5a1e8a:	ff d0                	call   rax
  5a1e8c:	85 c0                	test   eax,eax
  5a1e8e:	0f 95 c0             	setne  al
  5a1e91:	84 c0                	test   al,al
  5a1e93:	0f 84 b4 0a 00 00    	je     5a294d
  5a1e99:	c6 45 bb 00          	mov    BYTE PTR [rbp-0x45],0x0
  5a1e9d:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  5a1ea4:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5a1ea8:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5a1eac:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a1eb0:	48 89 c7             	mov    rdi,rax
  5a1eb3:	e8 60 6d 00 00       	call   5a8c18
  5a1eb8:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a1ebc:	48 89 82 d0 00 00 00 	mov    QWORD PTR [rdx+0xd0],rax
  5a1ec3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a1ec7:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a1ece:	48 85 c0             	test   rax,rax
  5a1ed1:	75 0a                	jne    5a1edd
  5a1ed3:	b8 00 00 00 00       	mov    eax,0x0
  5a1ed8:	e9 75 0a 00 00       	jmp    5a2952
  5a1edd:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a1ee1:	48 8d 4d a8          	lea    rcx,[rbp-0x58]
  5a1ee5:	48 8d 55 ac          	lea    rdx,[rbp-0x54]
  5a1ee9:	48 89 c6             	mov    rsi,rax
  5a1eec:	48 8b 05 f5 aa 8e 01 	mov    rax,QWORD PTR [rip+0x18eaaf5]        # 1e8c9e8
  5a1ef3:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5a1efa:	e8 01 e7 09 00       	call   640600
  5a1eff:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a1f03:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a1f0a:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  5a1f0d:	f3 0f 2a c2          	cvtsi2ss xmm0,edx
  5a1f11:	f3 0f 11 40 78       	movss  DWORD PTR [rax+0x78],xmm0
  5a1f16:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a1f1a:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a1f21:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  5a1f24:	f3 0f 2a c2          	cvtsi2ss xmm0,edx
  5a1f28:	f3 0f 11 40 7c       	movss  DWORD PTR [rax+0x7c],xmm0
  5a1f2d:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  5a1f31:	0f 57 c9             	xorps  xmm1,xmm1
  5a1f34:	0f 57 c0             	xorps  xmm0,xmm0
  5a1f37:	48 89 c7             	mov    rdi,rax
  5a1f3a:	e8 79 6a 00 00       	call   5a89b8
  5a1f3f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a1f43:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a1f4a:	48 83 c0 50          	add    rax,0x50
  5a1f4e:	f3 0f 7e 45 b0       	movq   xmm0,QWORD PTR [rbp-0x50]
  5a1f53:	48 89 c7             	mov    rdi,rax
  5a1f56:	e8 85 6a 00 00       	call   5a89e0
  5a1f5b:	84 c0                	test   al,al
  5a1f5d:	74 3c                	je     5a1f9b
  5a1f5f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a1f63:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a1f6a:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a1f6e:	48 8b 92 d0 00 00 00 	mov    rdx,QWORD PTR [rdx+0xd0]
  5a1f75:	48 8b 52 78          	mov    rdx,QWORD PTR [rdx+0x78]
  5a1f79:	48 89 50 50          	mov    QWORD PTR [rax+0x50],rdx
  5a1f7d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a1f81:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a1f88:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a1f8c:	48 8b 92 d0 00 00 00 	mov    rdx,QWORD PTR [rdx+0xd0]
  5a1f93:	48 8b 52 78          	mov    rdx,QWORD PTR [rdx+0x78]
  5a1f97:	48 89 50 58          	mov    QWORD PTR [rax+0x58],rdx
  5a1f9b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a1f9f:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a1fa6:	48 89 c7             	mov    rdi,rax
  5a1fa9:	e8 80 6c 00 00       	call   5a8c2e
  5a1fae:	48 85 c0             	test   rax,rax
  5a1fb1:	0f 95 c0             	setne  al
  5a1fb4:	84 c0                	test   al,al
  5a1fb6:	74 25                	je     5a1fdd
  5a1fb8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a1fbc:	48 8b 98 d0 00 00 00 	mov    rbx,QWORD PTR [rax+0xd0]
  5a1fc3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a1fc7:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a1fce:	48 89 c7             	mov    rdi,rax
  5a1fd1:	e8 72 6c 00 00       	call   5a8c48
  5a1fd6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5a1fd9:	48 89 43 58          	mov    QWORD PTR [rbx+0x58],rax
  5a1fdd:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5a1fe1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a1fe5:	48 89 d6             	mov    rsi,rdx
  5a1fe8:	48 89 c7             	mov    rdi,rax
  5a1feb:	e8 52 0a 00 00       	call   5a2a42
  5a1ff0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a1ff4:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a1ffb:	f3 0f 10 40 5c       	movss  xmm0,DWORD PTR [rax+0x5c]
  5a2000:	f3 0f 2c c8          	cvttss2si ecx,xmm0
  5a2004:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2008:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a200f:	f3 0f 10 40 58       	movss  xmm0,DWORD PTR [rax+0x58]
  5a2014:	f3 0f 2c d0          	cvttss2si edx,xmm0
  5a2018:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a201c:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a2023:	f3 0f 10 40 74       	movss  xmm0,DWORD PTR [rax+0x74]
  5a2028:	f3 0f 2c d8          	cvttss2si ebx,xmm0
  5a202c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2030:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a2037:	f3 0f 10 40 70       	movss  xmm0,DWORD PTR [rax+0x70]
  5a203c:	f3 0f 2c c0          	cvttss2si eax,xmm0
  5a2040:	89 de                	mov    esi,ebx
  5a2042:	89 c7                	mov    edi,eax
  5a2044:	e8 cf 40 f6 ff       	call   506118
  5a2049:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  5a204c:	83 7d c8 13          	cmp    DWORD PTR [rbp-0x38],0x13
  5a2050:	7f 4f                	jg     5a20a1
  5a2052:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2056:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a205d:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a2061:	48 8b 92 d0 00 00 00 	mov    rdx,QWORD PTR [rdx+0xd0]
  5a2068:	48 8b 52 58          	mov    rdx,QWORD PTR [rdx+0x58]
  5a206c:	48 89 50 50          	mov    QWORD PTR [rax+0x50],rdx
  5a2070:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2074:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a207b:	48 89 c7             	mov    rdi,rax
  5a207e:	e8 ab 6b 00 00       	call   5a8c2e
  5a2083:	48 83 f8 01          	cmp    rax,0x1
  5a2087:	0f 97 c0             	seta   al
  5a208a:	84 c0                	test   al,al
  5a208c:	74 13                	je     5a20a1
  5a208e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2092:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a2099:	48 89 c7             	mov    rdi,rax
  5a209c:	e8 c1 6b 00 00       	call   5a8c62
  5a20a1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a20a5:	8b 80 64 0f 00 00    	mov    eax,DWORD PTR [rax+0xf64]
  5a20ab:	85 c0                	test   eax,eax
  5a20ad:	0f 8e 94 00 00 00    	jle    5a2147
  5a20b3:	48 8b 05 0e c4 8e 01 	mov    rax,QWORD PTR [rip+0x18ec40e]        # 1e8e4c8
  5a20ba:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5a20bd:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a20c1:	8b 80 64 0f 00 00    	mov    eax,DWORD PTR [rax+0xf64]
  5a20c7:	89 d1                	mov    ecx,edx
  5a20c9:	29 c1                	sub    ecx,eax
  5a20cb:	48 8b 05 f6 c3 8e 01 	mov    rax,QWORD PTR [rip+0x18ec3f6]        # 1e8e4c8
  5a20d2:	8b 90 94 6f 12 00    	mov    edx,DWORD PTR [rax+0x126f94]
  5a20d8:	89 d0                	mov    eax,edx
  5a20da:	c1 e0 03             	shl    eax,0x3
  5a20dd:	01 d0                	add    eax,edx
  5a20df:	01 c0                	add    eax,eax
  5a20e1:	39 c1                	cmp    ecx,eax
  5a20e3:	7e 62                	jle    5a2147
  5a20e5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a20e9:	48 05 f8 0e 00 00    	add    rax,0xef8
  5a20ef:	48 89 c7             	mov    rdi,rax
  5a20f2:	e8 ad 91 fe ff       	call   58b2a4
  5a20f7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a20fb:	c7 80 64 0f 00 00 00 	mov    DWORD PTR [rax+0xf64],0x0
  5a2102:	00 00 00 
  5a2105:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2109:	c7 80 fc 0e 00 00 00 	mov    DWORD PTR [rax+0xefc],0x0
  5a2110:	00 00 00 
  5a2113:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2117:	c7 80 00 0f 00 00 00 	mov    DWORD PTR [rax+0xf00],0x0
  5a211e:	00 00 00 
  5a2121:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2125:	c7 80 24 0f 00 00 01 	mov    DWORD PTR [rax+0xf24],0x1
  5a212c:	00 00 00 
  5a212f:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2133:	c7 80 5c 0f 00 00 00 	mov    DWORD PTR [rax+0xf5c],0x0
  5a213a:	00 00 00 
  5a213d:	b8 01 00 00 00       	mov    eax,0x1
  5a2142:	e9 0b 08 00 00       	jmp    5a2952
  5a2147:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a214b:	8b 80 fc 0e 00 00    	mov    eax,DWORD PTR [rax+0xefc]
  5a2151:	85 c0                	test   eax,eax
  5a2153:	0f 84 bb 05 00 00    	je     5a2714
  5a2159:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  5a2160:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  5a2167:	00 
  5a2168:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a216c:	48 8b 80 a0 00 00 00 	mov    rax,QWORD PTR [rax+0xa0]
  5a2173:	48 85 c0             	test   rax,rax
  5a2176:	0f 84 ff 01 00 00    	je     5a237b
  5a217c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2180:	48 8b 80 a0 00 00 00 	mov    rax,QWORD PTR [rax+0xa0]
  5a2187:	83 e0 01             	and    eax,0x1
  5a218a:	84 c0                	test   al,al
  5a218c:	74 2e                	je     5a21bc
  5a218e:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a2192:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2196:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5a219d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a21a1:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5a21a4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a21a8:	48 8b 80 a0 00 00 00 	mov    rax,QWORD PTR [rax+0xa0]
  5a21af:	48 83 e8 01          	sub    rax,0x1
  5a21b3:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a21b7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5a21ba:	eb 0b                	jmp    5a21c7
  5a21bc:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a21c0:	48 8b 80 a0 00 00 00 	mov    rax,QWORD PTR [rax+0xa0]
  5a21c7:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5a21cb:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a21cf:	48 8b 92 a8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xa8]
  5a21d6:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5a21da:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  5a21de:	ba 00 00 00 00       	mov    edx,0x0
  5a21e3:	48 89 ce             	mov    rsi,rcx
  5a21e6:	48 89 df             	mov    rdi,rbx
  5a21e9:	ff d0                	call   rax
  5a21eb:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5a21ee:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  5a21f2:	0f 8e 83 01 00 00    	jle    5a237b
  5a21f8:	48 8b 05 c9 c2 8e 01 	mov    rax,QWORD PTR [rip+0x18ec2c9]        # 1e8e4c8
  5a21ff:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5a2206:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  5a2209:	89 d6                	mov    esi,edx
  5a220b:	48 89 c7             	mov    rdi,rax
  5a220e:	e8 1b 92 f1 ff       	call   4bb42e
  5a2213:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5a2217:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  5a221b:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  5a221f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2223:	48 89 ce             	mov    rsi,rcx
  5a2226:	48 89 c7             	mov    rdi,rax
  5a2229:	e8 3a 09 00 00       	call   5a2b68
  5a222e:	84 c0                	test   al,al
  5a2230:	0f 84 45 01 00 00    	je     5a237b
  5a2236:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5a223b:	0f 84 26 01 00 00    	je     5a2367
  5a2241:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2245:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5a224c:	0f bf d8             	movsx  ebx,ax
  5a224f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5a2253:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a2259:	be c0 00 00 00       	mov    esi,0xc0
  5a225e:	48 89 c7             	mov    rdi,rax
  5a2261:	e8 d4 25 f3 ff       	call   4d483a
  5a2266:	39 c3                	cmp    ebx,eax
  5a2268:	7f 44                	jg     5a22ae
  5a226a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a226e:	0f b7 90 d6 00 00 00 	movzx  edx,WORD PTR [rax+0xd6]
  5a2275:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5a2279:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5a2280:	66 39 c2             	cmp    dx,ax
  5a2283:	7f 29                	jg     5a22ae
  5a2285:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2289:	48 89 c7             	mov    rdi,rax
  5a228c:	e8 5d 7c f1 ff       	call   4b9eee
  5a2291:	85 c0                	test   eax,eax
  5a2293:	75 19                	jne    5a22ae
  5a2295:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2299:	be 00 40 00 00       	mov    esi,0x4000
  5a229e:	48 89 c7             	mov    rdi,rax
  5a22a1:	e8 3c 26 f3 ff       	call   4d48e2
  5a22a6:	85 c0                	test   eax,eax
  5a22a8:	0f 84 b9 00 00 00    	je     5a2367
  5a22ae:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5a22b2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a22b8:	be c2 00 00 00       	mov    esi,0xc2
  5a22bd:	48 89 c7             	mov    rdi,rax
  5a22c0:	e8 75 25 f3 ff       	call   4d483a
  5a22c5:	83 e0 01             	and    eax,0x1
  5a22c8:	83 f0 01             	xor    eax,0x1
  5a22cb:	84 c0                	test   al,al
  5a22cd:	0f 84 94 00 00 00    	je     5a2367
  5a22d3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5a22d7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a22dd:	be c1 00 00 00       	mov    esi,0xc1
  5a22e2:	48 89 c7             	mov    rdi,rax
  5a22e5:	e8 50 25 f3 ff       	call   4d483a
  5a22ea:	83 e0 02             	and    eax,0x2
  5a22ed:	85 c0                	test   eax,eax
  5a22ef:	75 76                	jne    5a2367
  5a22f1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a22f5:	be 00 40 00 00       	mov    esi,0x4000
  5a22fa:	48 89 c7             	mov    rdi,rax
  5a22fd:	e8 e0 25 f3 ff       	call   4d48e2
  5a2302:	85 c0                	test   eax,eax
  5a2304:	75 5a                	jne    5a2360
  5a2306:	48 8b 05 bb c1 8e 01 	mov    rax,QWORD PTR [rip+0x18ec1bb]        # 1e8e4c8
  5a230d:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5a2310:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2314:	8b 80 20 0f 00 00    	mov    eax,DWORD PTR [rax+0xf20]
  5a231a:	89 d1                	mov    ecx,edx
  5a231c:	29 c1                	sub    ecx,eax
  5a231e:	48 8b 05 a3 c1 8e 01 	mov    rax,QWORD PTR [rip+0x18ec1a3]        # 1e8e4c8
  5a2325:	8b 90 88 6f 12 00    	mov    edx,DWORD PTR [rax+0x126f88]
  5a232b:	89 d0                	mov    eax,edx
  5a232d:	c1 e0 03             	shl    eax,0x3
  5a2330:	01 d0                	add    eax,edx
  5a2332:	01 c0                	add    eax,eax
  5a2334:	39 c1                	cmp    ecx,eax
  5a2336:	7c 28                	jl     5a2360
  5a2338:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a233c:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  5a2340:	48 83 f8 41          	cmp    rax,0x41
  5a2344:	75 21                	jne    5a2367
  5a2346:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a234a:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  5a234e:	48 85 c0             	test   rax,rax
  5a2351:	74 0d                	je     5a2360
  5a2353:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2357:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  5a235b:	48 85 c0             	test   rax,rax
  5a235e:	75 07                	jne    5a2367
  5a2360:	b8 01 00 00 00       	mov    eax,0x1
  5a2365:	eb 05                	jmp    5a236c
  5a2367:	b8 00 00 00 00       	mov    eax,0x0
  5a236c:	84 c0                	test   al,al
  5a236e:	74 07                	je     5a2377
  5a2370:	c7 45 cc 01 00 00 00 	mov    DWORD PTR [rbp-0x34],0x1
  5a2377:	c6 45 bb 01          	mov    BYTE PTR [rbp-0x45],0x1
  5a237b:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  5a237f:	0f 84 52 03 00 00    	je     5a26d7
  5a2385:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5a2389:	be 05 00 00 00       	mov    esi,0x5
  5a238e:	48 89 c7             	mov    rdi,rax
  5a2391:	e8 70 25 f3 ff       	call   4d4906
  5a2396:	85 c0                	test   eax,eax
  5a2398:	0f 95 c0             	setne  al
  5a239b:	84 c0                	test   al,al
  5a239d:	0f 84 87 00 00 00    	je     5a242a
  5a23a3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a23a7:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  5a23ae:	48 85 c0             	test   rax,rax
  5a23b1:	0f 84 0c 05 00 00    	je     5a28c3
  5a23b7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a23bb:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  5a23c2:	83 e0 01             	and    eax,0x1
  5a23c5:	84 c0                	test   al,al
  5a23c7:	74 2e                	je     5a23f7
  5a23c9:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a23cd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a23d1:	48 8b 80 88 00 00 00 	mov    rax,QWORD PTR [rax+0x88]
  5a23d8:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a23dc:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5a23df:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a23e3:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  5a23ea:	48 83 e8 01          	sub    rax,0x1
  5a23ee:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a23f2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5a23f5:	eb 0b                	jmp    5a2402
  5a23f7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a23fb:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  5a2402:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5a2406:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a240a:	48 8b 92 88 00 00 00 	mov    rdx,QWORD PTR [rdx+0x88]
  5a2411:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5a2415:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  5a2419:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  5a241d:	48 89 ce             	mov    rsi,rcx
  5a2420:	48 89 df             	mov    rdi,rbx
  5a2423:	ff d0                	call   rax
  5a2425:	e9 99 04 00 00       	jmp    5a28c3
  5a242a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5a242e:	be 08 00 00 00       	mov    esi,0x8
  5a2433:	48 89 c7             	mov    rdi,rax
  5a2436:	e8 a7 24 f3 ff       	call   4d48e2
  5a243b:	85 c0                	test   eax,eax
  5a243d:	0f 95 c0             	setne  al
  5a2440:	84 c0                	test   al,al
  5a2442:	74 3d                	je     5a2481
  5a2444:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2448:	c7 80 fc 0e 00 00 00 	mov    DWORD PTR [rax+0xefc],0x0
  5a244f:	00 00 00 
  5a2452:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2456:	c7 80 00 0f 00 00 00 	mov    DWORD PTR [rax+0xf00],0x0
  5a245d:	00 00 00 
  5a2460:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2464:	c7 80 24 0f 00 00 01 	mov    DWORD PTR [rax+0xf24],0x1
  5a246b:	00 00 00 
  5a246e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2472:	c7 80 5c 0f 00 00 00 	mov    DWORD PTR [rax+0xf5c],0x0
  5a2479:	00 00 00 
  5a247c:	e9 42 04 00 00       	jmp    5a28c3
  5a2481:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2485:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  5a2489:	48 85 c0             	test   rax,rax
  5a248c:	74 77                	je     5a2505
  5a248e:	48 8b 05 d3 ba 8e 01 	mov    rax,QWORD PTR [rip+0x18ebad3]        # 1e8df68
  5a2495:	48 89 c7             	mov    rdi,rax
  5a2498:	e8 ed 25 f3 ff       	call   4d4a8a
  5a249d:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5a24a1:	8b 92 1c 0f 00 00    	mov    edx,DWORD PTR [rdx+0xf1c]
  5a24a7:	41 89 c5             	mov    r13d,eax
  5a24aa:	41 29 d5             	sub    r13d,edx
  5a24ad:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a24b1:	8b 98 18 0f 00 00    	mov    ebx,DWORD PTR [rax+0xf18]
  5a24b7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a24bb:	44 8b a0 18 0f 00 00 	mov    r12d,DWORD PTR [rax+0xf18]
  5a24c2:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a24c6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a24cc:	be 2f 00 00 00       	mov    esi,0x2f
  5a24d1:	48 89 c7             	mov    rdi,rax
  5a24d4:	e8 61 23 f3 ff       	call   4d483a
  5a24d9:	44 89 e1             	mov    ecx,r12d
  5a24dc:	0f af c8             	imul   ecx,eax
  5a24df:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5a24e4:	89 c8                	mov    eax,ecx
  5a24e6:	f7 ea                	imul   edx
  5a24e8:	c1 fa 05             	sar    edx,0x5
  5a24eb:	89 c8                	mov    eax,ecx
  5a24ed:	c1 f8 1f             	sar    eax,0x1f
  5a24f0:	89 d1                	mov    ecx,edx
  5a24f2:	29 c1                	sub    ecx,eax
  5a24f4:	89 c8                	mov    eax,ecx
  5a24f6:	8d 04 03             	lea    eax,[rbx+rax*1]
  5a24f9:	41 39 c5             	cmp    r13d,eax
  5a24fc:	7e 07                	jle    5a2505
  5a24fe:	b8 01 00 00 00       	mov    eax,0x1
  5a2503:	eb 05                	jmp    5a250a
  5a2505:	b8 00 00 00 00       	mov    eax,0x0
  5a250a:	84 c0                	test   al,al
  5a250c:	0f 84 3e 01 00 00    	je     5a2650
  5a2512:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2516:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  5a251a:	83 e0 01             	and    eax,0x1
  5a251d:	84 c0                	test   al,al
  5a251f:	74 28                	je     5a2549
  5a2521:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a2525:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2529:	48 8b 40 38          	mov    rax,QWORD PTR [rax+0x38]
  5a252d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a2531:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5a2534:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2538:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  5a253c:	48 83 e8 01          	sub    rax,0x1
  5a2540:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a2544:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5a2547:	eb 08                	jmp    5a2551
  5a2549:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a254d:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  5a2551:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5a2555:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a2559:	48 8b 52 38          	mov    rdx,QWORD PTR [rdx+0x38]
  5a255d:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5a2561:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  5a2565:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  5a2569:	48 89 ce             	mov    rsi,rcx
  5a256c:	48 89 df             	mov    rdi,rbx
  5a256f:	ff d0                	call   rax
  5a2571:	85 c0                	test   eax,eax
  5a2573:	0f 95 c0             	setne  al
  5a2576:	84 c0                	test   al,al
  5a2578:	74 4f                	je     5a25c9
  5a257a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a257e:	c7 80 68 0f 00 00 00 	mov    DWORD PTR [rax+0xf68],0x0
  5a2585:	00 00 00 
  5a2588:	48 8b 05 39 bf 8e 01 	mov    rax,QWORD PTR [rip+0x18ebf39]        # 1e8e4c8
  5a258f:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5a2592:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2596:	89 90 20 0f 00 00    	mov    DWORD PTR [rax+0xf20],edx
  5a259c:	48 8b 05 25 bf 8e 01 	mov    rax,QWORD PTR [rip+0x18ebf25]        # 1e8e4c8
  5a25a3:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5a25a6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a25aa:	89 90 1c 0f 00 00    	mov    DWORD PTR [rax+0xf1c],edx
  5a25b0:	48 8b 05 11 bf 8e 01 	mov    rax,QWORD PTR [rip+0x18ebf11]        # 1e8e4c8
  5a25b7:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5a25ba:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a25be:	89 90 60 0f 00 00    	mov    DWORD PTR [rax+0xf60],edx
  5a25c4:	e9 fa 02 00 00       	jmp    5a28c3
  5a25c9:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a25cd:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  5a25d4:	48 85 c0             	test   rax,rax
  5a25d7:	0f 84 e6 02 00 00    	je     5a28c3
  5a25dd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a25e1:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  5a25e8:	83 e0 01             	and    eax,0x1
  5a25eb:	84 c0                	test   al,al
  5a25ed:	74 2e                	je     5a261d
  5a25ef:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a25f3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a25f7:	48 8b 80 c8 00 00 00 	mov    rax,QWORD PTR [rax+0xc8]
  5a25fe:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a2602:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5a2605:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2609:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  5a2610:	48 83 e8 01          	sub    rax,0x1
  5a2614:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a2618:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5a261b:	eb 0b                	jmp    5a2628
  5a261d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2621:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  5a2628:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5a262c:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a2630:	48 8b 92 c8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xc8]
  5a2637:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5a263b:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  5a263f:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  5a2643:	48 89 ce             	mov    rsi,rcx
  5a2646:	48 89 df             	mov    rdi,rbx
  5a2649:	ff d0                	call   rax
  5a264b:	e9 73 02 00 00       	jmp    5a28c3
  5a2650:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2654:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  5a265b:	48 85 c0             	test   rax,rax
  5a265e:	0f 84 5f 02 00 00    	je     5a28c3
  5a2664:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2668:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  5a266f:	83 e0 01             	and    eax,0x1
  5a2672:	84 c0                	test   al,al
  5a2674:	74 2e                	je     5a26a4
  5a2676:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a267a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a267e:	48 8b 80 c8 00 00 00 	mov    rax,QWORD PTR [rax+0xc8]
  5a2685:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a2689:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5a268c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2690:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  5a2697:	48 83 e8 01          	sub    rax,0x1
  5a269b:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a269f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5a26a2:	eb 0b                	jmp    5a26af
  5a26a4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a26a8:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  5a26af:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5a26b3:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a26b7:	48 8b 92 c8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xc8]
  5a26be:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5a26c2:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  5a26c6:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  5a26ca:	48 89 ce             	mov    rsi,rcx
  5a26cd:	48 89 df             	mov    rdi,rbx
  5a26d0:	ff d0                	call   rax
  5a26d2:	e9 ec 01 00 00       	jmp    5a28c3
  5a26d7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a26db:	c7 80 fc 0e 00 00 00 	mov    DWORD PTR [rax+0xefc],0x0
  5a26e2:	00 00 00 
  5a26e5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a26e9:	c7 80 00 0f 00 00 00 	mov    DWORD PTR [rax+0xf00],0x0
  5a26f0:	00 00 00 
  5a26f3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a26f7:	c7 80 24 0f 00 00 01 	mov    DWORD PTR [rax+0xf24],0x1
  5a26fe:	00 00 00 
  5a2701:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2705:	c7 80 5c 0f 00 00 00 	mov    DWORD PTR [rax+0xf5c],0x0
  5a270c:	00 00 00 
  5a270f:	e9 af 01 00 00       	jmp    5a28c3
  5a2714:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2718:	48 8b 40 50          	mov    rax,QWORD PTR [rax+0x50]
  5a271c:	48 85 c0             	test   rax,rax
  5a271f:	74 70                	je     5a2791
  5a2721:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2725:	48 8b 40 50          	mov    rax,QWORD PTR [rax+0x50]
  5a2729:	83 e0 01             	and    eax,0x1
  5a272c:	84 c0                	test   al,al
  5a272e:	74 28                	je     5a2758
  5a2730:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a2734:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2738:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  5a273c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a2740:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5a2743:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2747:	48 8b 40 50          	mov    rax,QWORD PTR [rax+0x50]
  5a274b:	48 83 e8 01          	sub    rax,0x1
  5a274f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a2753:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5a2756:	eb 08                	jmp    5a2760
  5a2758:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a275c:	48 8b 40 50          	mov    rax,QWORD PTR [rax+0x50]
  5a2760:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5a2764:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a2768:	48 8b 52 58          	mov    rdx,QWORD PTR [rdx+0x58]
  5a276c:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5a2770:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  5a2774:	ba 00 00 00 00       	mov    edx,0x0
  5a2779:	48 89 ce             	mov    rsi,rcx
  5a277c:	48 89 df             	mov    rdi,rbx
  5a277f:	ff d0                	call   rax
  5a2781:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5a2784:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  5a2788:	74 07                	je     5a2791
  5a278a:	b8 01 00 00 00       	mov    eax,0x1
  5a278f:	eb 05                	jmp    5a2796
  5a2791:	b8 00 00 00 00       	mov    eax,0x0
  5a2796:	84 c0                	test   al,al
  5a2798:	0f 84 25 01 00 00    	je     5a28c3
  5a279e:	48 8b 05 23 bd 8e 01 	mov    rax,QWORD PTR [rip+0x18ebd23]        # 1e8e4c8
  5a27a5:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5a27ac:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  5a27af:	89 d6                	mov    esi,edx
  5a27b1:	48 89 c7             	mov    rdi,rax
  5a27b4:	e8 75 8c f1 ff       	call   4bb42e
  5a27b9:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5a27bd:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5a27c1:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  5a27c5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a27c9:	48 89 ce             	mov    rsi,rcx
  5a27cc:	48 89 c7             	mov    rdi,rax
  5a27cf:	e8 94 03 00 00       	call   5a2b68
  5a27d4:	84 c0                	test   al,al
  5a27d6:	0f 84 e7 00 00 00    	je     5a28c3
  5a27dc:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  5a27e1:	0f 84 8a 00 00 00    	je     5a2871
  5a27e7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a27eb:	48 89 c7             	mov    rdi,rax
  5a27ee:	e8 c9 20 f3 ff       	call   4d48bc
  5a27f3:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  5a27f6:	89 c6                	mov    esi,eax
  5a27f8:	48 8b 05 c9 bc 8e 01 	mov    rax,QWORD PTR [rip+0x18ebcc9]        # 1e8e4c8
  5a27ff:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5a2803:	e8 9c 78 f2 ff       	call   4ca0a4
  5a2808:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5a280c:	8b 92 10 0f 00 00    	mov    edx,DWORD PTR [rdx+0xf10]
  5a2812:	39 d0                	cmp    eax,edx
  5a2814:	7d 5b                	jge    5a2871
  5a2816:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a281a:	48 89 c7             	mov    rdi,rax
  5a281d:	e8 cc 76 f1 ff       	call   4b9eee
  5a2822:	85 c0                	test   eax,eax
  5a2824:	75 44                	jne    5a286a
  5a2826:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a282a:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5a2831:	0f bf d8             	movsx  ebx,ax
  5a2834:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a2838:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a283e:	be c0 00 00 00       	mov    esi,0xc0
  5a2843:	48 89 c7             	mov    rdi,rax
  5a2846:	e8 ef 1f f3 ff       	call   4d483a
  5a284b:	39 c3                	cmp    ebx,eax
  5a284d:	7f 1b                	jg     5a286a
  5a284f:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2853:	0f b7 90 d6 00 00 00 	movzx  edx,WORD PTR [rax+0xd6]
  5a285a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a285e:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5a2865:	66 39 c2             	cmp    dx,ax
  5a2868:	7e 07                	jle    5a2871
  5a286a:	b8 01 00 00 00       	mov    eax,0x1
  5a286f:	eb 05                	jmp    5a2876
  5a2871:	b8 00 00 00 00       	mov    eax,0x0
  5a2876:	84 c0                	test   al,al
  5a2878:	74 45                	je     5a28bf
  5a287a:	48 8b 05 47 bc 8e 01 	mov    rax,QWORD PTR [rip+0x18ebc47]        # 1e8e4c8
  5a2881:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5a2884:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a2888:	89 90 20 0f 00 00    	mov    DWORD PTR [rax+0xf20],edx
  5a288e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a2892:	48 89 c7             	mov    rdi,rax
  5a2895:	e8 30 76 f1 ff       	call   4b9eca
  5a289a:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5a289e:	89 82 fc 0e 00 00    	mov    DWORD PTR [rdx+0xefc],eax
  5a28a4:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a28a8:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  5a28ab:	89 90 00 0f 00 00    	mov    DWORD PTR [rax+0xf00],edx
  5a28b1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5a28b5:	c7 80 24 0f 00 00 00 	mov    DWORD PTR [rax+0xf24],0x0
  5a28bc:	00 00 00 
  5a28bf:	c6 45 bb 01          	mov    BYTE PTR [rbp-0x45],0x1
  5a28c3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a28c7:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  5a28ce:	48 85 c0             	test   rax,rax
  5a28d1:	74 7a                	je     5a294d
  5a28d3:	0f b6 45 bb          	movzx  eax,BYTE PTR [rbp-0x45]
  5a28d7:	83 f0 01             	xor    eax,0x1
  5a28da:	84 c0                	test   al,al
  5a28dc:	74 6f                	je     5a294d
  5a28de:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a28e2:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  5a28e9:	83 e0 01             	and    eax,0x1
  5a28ec:	84 c0                	test   al,al
  5a28ee:	74 2e                	je     5a291e
  5a28f0:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a28f4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a28f8:	48 8b 80 b8 00 00 00 	mov    rax,QWORD PTR [rax+0xb8]
  5a28ff:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a2903:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5a2906:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a290a:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  5a2911:	48 83 e8 01          	sub    rax,0x1
  5a2915:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a2919:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5a291c:	eb 0b                	jmp    5a2929
  5a291e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5a2922:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  5a2929:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5a292d:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5a2931:	48 8b 92 b8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xb8]
  5a2938:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5a293c:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  5a2940:	ba 00 00 00 00       	mov    edx,0x0
  5a2945:	48 89 ce             	mov    rsi,rcx
  5a2948:	48 89 df             	mov    rdi,rbx
  5a294b:	ff d0                	call   rax
  5a294d:	b8 01 00 00 00       	mov    eax,0x1
  5a2952:	48 83 c4 58          	add    rsp,0x58
  5a2956:	5b                   	pop    rbx
  5a2957:	41 5c                	pop    r12
  5a2959:	41 5d                	pop    r13
  5a295b:	c9                   	leave
  5a295c:	c3                   	ret
