  7ab79a:	55                   	push   rbp
  7ab79b:	48 89 e5             	mov    rbp,rsp
  7ab79e:	53                   	push   rbx
  7ab79f:	48 83 ec 78          	sub    rsp,0x78
  7ab7a3:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  7ab7a7:	89 75 84             	mov    DWORD PTR [rbp-0x7c],esi
  7ab7aa:	c6 45 e0 2f          	mov    BYTE PTR [rbp-0x20],0x2f
  7ab7ae:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  7ab7b2:	8b 00                	mov    eax,DWORD PTR [rax]
  7ab7b4:	89 45 e1             	mov    DWORD PTR [rbp-0x1f],eax
  7ab7b7:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  7ab7ba:	88 45 e5             	mov    BYTE PTR [rbp-0x1b],al
  7ab7bd:	c7 45 90 00 00 00 00 	mov    DWORD PTR [rbp-0x70],0x0
  7ab7c4:	c7 45 94 20 00 00 00 	mov    DWORD PTR [rbp-0x6c],0x20
  7ab7cb:	c7 45 98 f0 ff ff ff 	mov    DWORD PTR [rbp-0x68],0xfffffff0
  7ab7d2:	c7 45 9c 20 00 00 00 	mov    DWORD PTR [rbp-0x64],0x20
  7ab7d9:	c7 45 a0 f0 ff ff ff 	mov    DWORD PTR [rbp-0x60],0xfffffff0
  7ab7e0:	c7 45 a4 00 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x0
  7ab7e7:	c7 45 a8 f0 ff ff ff 	mov    DWORD PTR [rbp-0x58],0xfffffff0
  7ab7ee:	c7 45 ac e0 ff ff ff 	mov    DWORD PTR [rbp-0x54],0xffffffe0
  7ab7f5:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  7ab7fc:	c7 45 b4 e0 ff ff ff 	mov    DWORD PTR [rbp-0x4c],0xffffffe0
  7ab803:	c7 45 b8 10 00 00 00 	mov    DWORD PTR [rbp-0x48],0x10
  7ab80a:	c7 45 bc e0 ff ff ff 	mov    DWORD PTR [rbp-0x44],0xffffffe0
  7ab811:	c7 45 c0 10 00 00 00 	mov    DWORD PTR [rbp-0x40],0x10
  7ab818:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  7ab81f:	c7 45 c8 10 00 00 00 	mov    DWORD PTR [rbp-0x38],0x10
  7ab826:	c7 45 cc 20 00 00 00 	mov    DWORD PTR [rbp-0x34],0x20
  7ab82d:	c7 45 dc 64 00 00 00 	mov    DWORD PTR [rbp-0x24],0x64
  7ab834:	48 8b 05 2d 27 6e 01 	mov    rax,QWORD PTR [rip+0x16e272d]        # 1e8df68
  7ab83b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7ab83e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  7ab842:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  7ab845:	48 98                	cdqe
  7ab847:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  7ab84e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7ab852:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  7ab856:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  7ab85a:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  7ab85d:	48 98                	cdqe
  7ab85f:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  7ab866:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  7ab86a:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  7ab86e:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  7ab872:	41 b8 00 00 00 00    	mov    r8d,0x0
  7ab878:	48 89 d1             	mov    rcx,rdx
  7ab87b:	ba 06 00 00 00       	mov    edx,0x6
  7ab880:	48 89 c6             	mov    rsi,rax
  7ab883:	48 89 df             	mov    rdi,rbx
  7ab886:	e8 ed 5b f2 ff       	call   6d1478
  7ab88b:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  7ab892:	e9 a7 00 00 00       	jmp    7ab93e
  7ab897:	48 8b 05 ca 26 6e 01 	mov    rax,QWORD PTR [rip+0x16e26ca]        # 1e8df68
  7ab89e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7ab8a1:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  7ab8a5:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  7ab8a8:	48 98                	cdqe
  7ab8aa:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  7ab8b1:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7ab8b5:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  7ab8b9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  7ab8bd:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  7ab8c0:	48 98                	cdqe
  7ab8c2:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  7ab8c9:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7ab8cd:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  7ab8d0:	48 63 d2             	movsxd rdx,edx
  7ab8d3:	48 83 c2 48          	add    rdx,0x48
  7ab8d7:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  7ab8db:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  7ab8de:	83 7d e8 ff          	cmp    DWORD PTR [rbp-0x18],0xffffffff
  7ab8e2:	74 55                	je     7ab939
  7ab8e4:	48 8b 05 7d 26 6e 01 	mov    rax,QWORD PTR [rip+0x16e267d]        # 1e8df68
  7ab8eb:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7ab8ee:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  7ab8f2:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  7ab8f5:	48 98                	cdqe
  7ab8f7:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  7ab8fe:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7ab902:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  7ab906:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  7ab909:	48 98                	cdqe
  7ab90b:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  7ab912:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  7ab916:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  7ab91a:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  7ab91e:	41 b8 00 00 00 00    	mov    r8d,0x0
  7ab924:	48 89 d1             	mov    rcx,rdx
  7ab927:	ba 06 00 00 00       	mov    edx,0x6
  7ab92c:	48 89 c6             	mov    rsi,rax
  7ab92f:	48 89 df             	mov    rdi,rbx
  7ab932:	e8 41 5b f2 ff       	call   6d1478
  7ab937:	eb 01                	jmp    7ab93a
  7ab939:	90                   	nop
  7ab93a:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  7ab93e:	83 7d ec 07          	cmp    DWORD PTR [rbp-0x14],0x7
  7ab942:	0f 9e c0             	setle  al
  7ab945:	84 c0                	test   al,al
  7ab947:	0f 85 4a ff ff ff    	jne    7ab897
  7ab94d:	48 83 c4 78          	add    rsp,0x78
  7ab951:	5b                   	pop    rbx
  7ab952:	c9                   	leave
  7ab953:	c3                   	ret
