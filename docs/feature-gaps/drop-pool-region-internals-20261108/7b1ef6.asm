  7b1ef6:	55                   	push   rbp
  7b1ef7:	48 89 e5             	mov    rbp,rsp
  7b1efa:	53                   	push   rbx
  7b1efb:	48 83 ec 48          	sub    rsp,0x48
  7b1eff:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  7b1f03:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  7b1f06:	8b 4d 28             	mov    ecx,DWORD PTR [rbp+0x28]
  7b1f09:	8b 55 2c             	mov    edx,DWORD PTR [rbp+0x2c]
  7b1f0c:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  7b1f0f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7b1f13:	48 8b 75 10          	mov    rsi,QWORD PTR [rbp+0x10]
  7b1f17:	48 89 34 24          	mov    QWORD PTR [rsp],rsi
  7b1f1b:	48 8b 75 18          	mov    rsi,QWORD PTR [rbp+0x18]
  7b1f1f:	48 89 74 24 08       	mov    QWORD PTR [rsp+0x8],rsi
  7b1f24:	48 8b 75 20          	mov    rsi,QWORD PTR [rbp+0x20]
  7b1f28:	48 89 74 24 10       	mov    QWORD PTR [rsp+0x10],rsi
  7b1f2d:	89 de                	mov    esi,ebx
  7b1f2f:	48 89 c7             	mov    rdi,rax
  7b1f32:	e8 cb 01 00 00       	call   7b2102
  7b1f37:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  7b1f3a:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  7b1f3e:	79 0a                	jns    7b1f4a
  7b1f40:	b8 ff ff ff ff       	mov    eax,0xffffffff
  7b1f45:	e9 b1 01 00 00       	jmp    7b20fb
  7b1f4a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7b1f4e:	48 89 c7             	mov    rdi,rax
  7b1f51:	e8 a4 15 00 00       	call   7b34fa
  7b1f56:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  7b1f5a:	48 8b 4a 28          	mov    rcx,QWORD PTR [rdx+0x28]
  7b1f5e:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  7b1f61:	48 63 d2             	movsxd rdx,edx
  7b1f64:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  7b1f6b:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  7b1f6f:	89 c6                	mov    esi,eax
  7b1f71:	48 89 d7             	mov    rdi,rdx
  7b1f74:	e8 17 8c ff ff       	call   7aab90
  7b1f79:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7b1f7d:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b1f81:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  7b1f84:	48 98                	cdqe
  7b1f86:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b1f8d:	48 01 c2             	add    rdx,rax
  7b1f90:	8b 45 30             	mov    eax,DWORD PTR [rbp+0x30]
  7b1f93:	89 42 64             	mov    DWORD PTR [rdx+0x64],eax
  7b1f96:	0f b6 45 3c          	movzx  eax,BYTE PTR [rbp+0x3c]
  7b1f9a:	84 c0                	test   al,al
  7b1f9c:	0f 84 0b 01 00 00    	je     7b20ad
  7b1fa2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7b1fa6:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b1faa:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  7b1fad:	48 98                	cdqe
  7b1faf:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b1fb6:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b1fba:	48 89 c7             	mov    rdi,rax
  7b1fbd:	e8 a4 9a ff ff       	call   7aba66
  7b1fc2:	83 f8 02             	cmp    eax,0x2
  7b1fc5:	0f 94 c0             	sete   al
  7b1fc8:	84 c0                	test   al,al
  7b1fca:	0f 84 8d 00 00 00    	je     7b205d
  7b1fd0:	8b 45 2c             	mov    eax,DWORD PTR [rbp+0x2c]
  7b1fd3:	83 f8 01             	cmp    eax,0x1
  7b1fd6:	7e 4f                	jle    7b2027
  7b1fd8:	48 8b 05 e1 b1 6d 01 	mov    rax,QWORD PTR [rip+0x16db1e1]        # 1e8d1c0
  7b1fdf:	48 8d 80 00 9c 00 00 	lea    rax,[rax+0x9c00]
  7b1fe6:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  7b1fea:	48 8b 4a 28          	mov    rcx,QWORD PTR [rdx+0x28]
  7b1fee:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  7b1ff1:	48 63 d2             	movsxd rdx,edx
  7b1ff4:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  7b1ffb:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  7b1fff:	48 8d 5a 40          	lea    rbx,[rdx+0x40]
  7b2003:	48 8d 55 28          	lea    rdx,[rbp+0x28]
  7b2007:	48 83 c2 14          	add    rdx,0x14
  7b200b:	48 89 d1             	mov    rcx,rdx
  7b200e:	48 89 c2             	mov    rdx,rax
  7b2011:	48 8d 35 93 4b c4 00 	lea    rsi,[rip+0xc44b93]        # 13f6bab
  7b2018:	48 89 df             	mov    rdi,rbx
  7b201b:	b8 00 00 00 00       	mov    eax,0x0
  7b2020:	e8 93 9f c9 ff       	call   44bfb8
  7b2025:	eb 6a                	jmp    7b2091
  7b2027:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7b202b:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b202f:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  7b2032:	48 98                	cdqe
  7b2034:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b203b:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b203f:	48 83 c0 40          	add    rax,0x40
  7b2043:	48 8d 55 28          	lea    rdx,[rbp+0x28]
  7b2047:	48 8d 4a 14          	lea    rcx,[rdx+0x14]
  7b204b:	ba 20 00 00 00       	mov    edx,0x20
  7b2050:	48 89 ce             	mov    rsi,rcx
  7b2053:	48 89 c7             	mov    rdi,rax
  7b2056:	e8 ad 8f c9 ff       	call   44b008
  7b205b:	eb 34                	jmp    7b2091
  7b205d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7b2061:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b2065:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  7b2068:	48 98                	cdqe
  7b206a:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b2071:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b2075:	48 83 c0 40          	add    rax,0x40
  7b2079:	48 8d 55 28          	lea    rdx,[rbp+0x28]
  7b207d:	48 8d 4a 14          	lea    rcx,[rdx+0x14]
  7b2081:	ba 20 00 00 00       	mov    edx,0x20
  7b2086:	48 89 ce             	mov    rsi,rcx
  7b2089:	48 89 c7             	mov    rdi,rax
  7b208c:	e8 77 8f c9 ff       	call   44b008
  7b2091:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7b2095:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b2099:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  7b209c:	48 98                	cdqe
  7b209e:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b20a5:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b20a9:	c6 40 5f 00          	mov    BYTE PTR [rax+0x5f],0x0
  7b20ad:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  7b20b0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7b20b4:	89 d6                	mov    esi,edx
  7b20b6:	48 89 c7             	mov    rdi,rax
  7b20b9:	e8 86 04 00 00       	call   7b2544
  7b20be:	48 8b 05 a3 be 6d 01 	mov    rax,QWORD PTR [rip+0x16dbea3]        # 1e8df68
  7b20c5:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7b20c8:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  7b20cb:	48 98                	cdqe
  7b20cd:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  7b20d4:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b20d8:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  7b20dc:	8b 45 14             	mov    eax,DWORD PTR [rbp+0x14]
  7b20df:	48 98                	cdqe
  7b20e1:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  7b20e8:	48 01 c2             	add    rdx,rax
  7b20eb:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  7b20ee:	89 c6                	mov    esi,eax
  7b20f0:	48 89 d7             	mov    rdi,rdx
  7b20f3:	e8 32 d2 f1 ff       	call   6cf32a
  7b20f8:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  7b20fb:	48 83 c4 48          	add    rsp,0x48
  7b20ff:	5b                   	pop    rbx
  7b2100:	c9                   	leave
  7b2101:	c3                   	ret
